# Product Search

[![build](https://github.com/avshaheen/ProductSearch/actions/workflows/ci.yml/badge.svg)](https://github.com/avshaheen/ProductSearch/actions/workflows/ci.yml)

Semantic search for a product catalog. A shopper describes what they need, for example *"keep my coffee hot"*, and gets the insulated travel mug, even though none of those words appear in the product's text.

It uses the same stack and the same 3-project layout as Chat with PDF and Support Assistant. It is the smallest of the three because it needs **no chat model**: the search only compares embeddings.

- **Search** (`/search`): the search box, with three modes (*Semantic*, *Keyword*, *Compare both*), a category filter and a max price. Each result shows a "% match" score. Click a product to see **similar products**.
- **Products** (`/products`): add, edit and delete products. *Add sample products* loads 24 examples.

## How it works

```
Saving a product (indexing)
  "Thermo&Co Insulated Travel Mug. Category: Home & Kitchen. Brand: Thermo&Co. Double-wall vacuum steel keeps drinks hot..."
     -> nomic-embed-text -> 768 numbers -> saved in Products.Embedding (vector(768), HNSW index)

Searching
  "keep my coffee hot" -> nomic-embed-text -> 768 numbers
     -> SQL: WHERE category/price filters
             AND embedding <=> query  <= MaxDistance     (<=> is pgvector's cosine distance)
             ORDER BY embedding <=> query
             LIMIT 12
     -> score = 1 - distance   (1 = same meaning)

Similar products
  The clicked product's own embedding is the "query". No call to Ollama is needed.
```

**Keyword mode** is ordinary SQL `ILIKE '%word%'` on name, brand, category and description, and every word must appear somewhere. Use *Compare both* to see why semantic search exists: keyword search finds nothing for "help me sleep better", while semantic search finds the weighted blanket.

## Run it

You need PostgreSQL 17 + pgvector on port 5433 and the Ollama app with `nomic-embed-text`. `llama3.2` is not needed for this app.

1. Open `backend/ProductSearch.slnx` in Visual Studio and build it.
2. Copy `ProductSearch.Application/appsettings.Development.example.json` to `appsettings.Development.json` in the same folder and put in your PostgreSQL password. (That file is git-ignored, so your password never ends up on GitHub.)
3. Package Manager Console:
   ```
   Add-Migration InitialCreate -Project ProductSearch.DataAccess -StartupProject ProductSearch.Application
   ```
4. Press **F5**. `http://localhost:5100/api/health` should show `OK` for both.
5. Start the frontend:
   ```
   cd frontend
   npm install
   npm start
   ```
   Then open http://localhost:4200.
6. Go to **Products**, then click **Add sample products**.
7. Go to **Search**, pick **Compare both**, and click the example searches.

Ports: Chat with PDF uses 5080, Support Assistant 5090 and Product Search 5100, so the APIs can run together. The frontends all use 4200, so run one at a time.

## Project map

```
backend/
  ProductSearch.Domain/        Entities/Product (with its Embedding)
  ProductSearch.DataAccess/    AppDbContext, EntityConfigurations/ProductConfigs (vector(768), HNSW + category index), Migrations
  ProductSearch.Application/
    Controllers/               ProductsController (catalog + similar), SearchController, HealthController
    Services/                  EmbeddingService (Ollama), ProductService (indexing), SearchService (semantic, keyword, similar), SampleProducts
    Models/                    SearchMode, RequestModels (SaveProductVM, SearchRequestVM), ResponseModels (ProductVM, SearchResultVM)
    Configurations/            OllamaConfigs, SearchConfigs
    ProductSearch.Application.http   Try every endpoint from Visual Studio

frontend/src/app/
  core/api/                    products-api, search-api
  shared/product-card          One result card with the score bar
  features/search | products
```

## Compared with the other two apps

| | Chat with PDF | Support Assistant | Product Search |
| --- | --- | --- | --- |
| What gets an embedding | PDF chunks | Article chunks | Each whole product (no chunks) |
| AI models | embeddings + chat | embeddings + chat | embeddings only |
| Result | An answer written by the AI | An answer, or a hand-off to a human | A ranked list of products |
| New ideas | background worker | distance threshold, hand-off | filters + vector search together, keyword vs semantic, "similar items" |

## Things to try

- **Price is not in the embedding.** Embedding models don't understand numbers like "under 200" well, so price and category are normal SQL filters. Search "cheap headphones" with *Max price* empty, then set it to 300.
- **Tuning `Search:MaxDistance`** (default 0.65): the API console logs the scores of every search. Raise the value if good products are missing, and lower it if unrelated products show up.
- **Next step (hybrid search):** run both searches and merge the two lists. Products found by both rank highest, so exact names and model numbers ("Quiet 700") work as well as descriptions.
