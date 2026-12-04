```mermaid
erDiagram
    Customer ||--o{ Order : places
    Store ||--o{ Order : receives
    Driver |o--o{ Order : delivers
    Address ||--o{ Order : assigns
    Address ||--o{ Store : assigns
    Driver ||--o{ License : owns
    Driver ||--o{ Vehicle : drives
```