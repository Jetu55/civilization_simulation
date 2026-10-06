```mermaid
sequenceDiagram
    autonumber
    actor DirectorA as Civilization A (Director)
    participant TraderA as Civ A: ResourceTraderExecutor
    participant RMA as Civ A: ResourceManager
    participant Board as BountyBoardService / Board
    participant MonB as Civ B: BountyMonitor
    participant ExecB as Civ B: BountyBidExecutor
    participant HandlerB as Civ B: BountyBidHandler
    participant RMB as Civ B: ResourceManager
    participant Req as ResourceBountyRequest
    participant Rel as RelationManagers

    %% 1. Fázis: Kiírás
    Note over DirectorA, RMA: 1. Fázis: Kereskedelmi kérelem közzététele
    DirectorA->>TraderA: TryPlaceResourceBounty(Wood)
    TraderA->>RMA: TryReserveResource(Food, 50)
    RMA-->>TraderA: Sikeres zárolás (Reserved += 50)
    TraderA->>Req: new ResourceBountyRequest(CivA, Food, 50, Wood, 20s)
    TraderA->>Board: PostRequest(request)
    Board->>Req: AssignBoardData(id, expiryTimestamp)

    %% 2. Fázis: Detektálás és Ajánlattétel
    Note over MonB, RMB: 2. Fázis: Észlelés és Double Dispatch alapú licit
    MonB->>Board: GetLastSeenRequestIndex()
    Board-->>MonB: Új kérelem elérhető!
    MonB->>ExecB: Trigger: Új bounty a táblán
    ExecB->>Board: Lekéri az új kéréseket
    ExecB->>Req: DirectBidSubmission(handlerB)
    Req->>HandlerB: HandleResourceBountyBid(this)
    
    HandlerB->>RMB: GetStorageLevel(Wood) és GetStorageLevel(Food)
    HandlerB->>RMB: TryReserveResource(Wood, 35)
    RMB-->>HandlerB: Sikeres zárolás
    HandlerB->>Req: TrySubmitBid(ResourceBountyBid(CivB, 35))
    Req-->>HandlerB: Ajánlat rögzítve

    %% 3. Fázis: Feloldás és Tranzakció
    Note over Board, Rel: 3. Fázis: Időbélyeg lejárata és tranzakció lezárása
    Board->>Board: UpdateBoard() [Time >= ExpiryTimestamp]
    Board->>Req: Resolve(context)
    
    Req->>Req: EvaluateBids() (Diplomáciai súlyozás és rendezés)
    
    alt Legjobb ajánlat elfogadása (Civ B)
        Req->>RMA: ConsumeReservedResource(Food, 50)
        Req->>RMB: ConsumeReservedResource(Wood, 35)
        Req->>RMA: AddResource(Wood, 35)
        Req->>RMB: AddResource(Food, 50)
        Req->>Rel: Civ A & B kapcsolat javítása (+50)
    else Elutasított licitek (ha voltak)
        Req->>RMB: ReleaseReservedResource(Wood, összeg)
        Req->>Rel: Kapcsolat romlása a visszautasítás miatt (-20)
    end

    Board->>Board: RemoveRequest(request)
```