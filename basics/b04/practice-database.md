```mermaid
erDiagram
    Customer ||--o{ Order : places
    Store ||--o{ Order : receives
    Driver |o--o{ Order : delivers
    Address ||--o{ Order : assignes
    Address ||--o{ Store : assignes
    Driver ||--o{ License : owns
    Driver ||--o{ Vehicle : drives
```