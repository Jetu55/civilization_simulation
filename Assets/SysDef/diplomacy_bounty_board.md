```mermaid
classDiagram
    direction TB

    class ICivilizationIdentifier {
        <<interface>>
        +GetCivilization(byte civId) Civilization
    }

    class BountyBoardService {
        +BountyBoard GlobalBoard
        -Dictionary~byte, Civilization~ civDict
        -AutoTimedAction refreshAction
        +Run()
        +GetCivilization(byte civId) Civilization
        -UpdateBoard()
    }
    ICivilizationIdentifier <|.. BountyBoardService

    class BountyBoard {
        -List~BountyRequest~ requests
        -int idCounter
        +Requests IReadOnlyList~BountyRequest~
        +PostRequest(BountyRequest req)
        +GetLastSeenRequestIndex(int lastSeenId) int
        +RemoveRequest(BountyRequest request)
    }
    BountyBoardService o-- BountyBoard

    class BountyRequest {
        <<abstract>>
        +int Id
        +byte CreatorCivId
        +float ExpiryTimestamp
        +bool IsResolved
        +AssignBoardData(int assignedId)
        +DirectBidSubmission(BountyBidHandler handler)*
        +TrySubmitBid(IBountyBid bid)* bool
        +Resolve(ICivilizationIdentifier context)*
    }
    BountyBoard o-- BountyRequest

    class ResourceBountyRequest {
        +ResourceGroup OfferedType
        +float OfferedAmount
        +ResourceGroup RequestedType
        -List~ResourceBountyBid~ bids
        +DirectBidSubmission(BountyBidHandler handler)
        +TrySubmitBid(IBountyBid bid) bool
        +Resolve(ICivilizationIdentifier context)
        -EvaluateBids()
        -AcceptBid()
        -HandleRejectedBid()
    }
    BountyRequest <|-- ResourceBountyRequest

    class IBountyBid {
        <<interface>>
        +byte BidderCivId
    }

    class ResourceBountyBid {
        +byte BidderCivId
        +float OfferedAmount
    }
    IBountyBid <|.. ResourceBountyBid
    ResourceBountyRequest o-- ResourceBountyBid

    class BountyBidHandler {
        -byte civId
        -ResourceManager resourceManager
        -RelationManager relationManager
        +HandleResourceBountyBid(ResourceBountyRequest request)
    }

    class BountyBidExecutor {
        -BountyBidHandler bountyBidHandler
        -BountyManager bountyManager
        +HandleBounties()
    }

    class ResourceTraderExecutor {
        -byte civId
        -ResourceManager rm
        -BountyManager bm
        +TryPlaceResourceBounty(ResourceGroup resGroup) bool
    }

    class RelationManager {
        -Dictionary~byte, Relation~ Relations
        +GetRelationStatus(byte civId) RelationStatus
        +TryAddRelationValue(byte civId, float amount) bool
    }

    BountyBidExecutor --> BountyBidHandler : Delegálja az ajánlattételt
    BountyBidExecutor --> BountyBoard : Lekéri az új kéréseket
    ResourceTraderExecutor --> BountyBoard : Kihelyezi a cserekérelmet
    BountyBidHandler --> ResourceBountyRequest : Beküldi az ajánlatot (TrySubmitBid)
    ResourceBountyRequest ..> BountyBidHandler : Double Dispatch (DirectBidSubmission)
    ResourceBountyRequest --> RelationManager : Kapcsolati pontszám frissítése
```