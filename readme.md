# Project Architecture Diagram

+-----------------------+

React Frontend (TS)

- UI: Villages
- Buildings
- Troops
- Map & Reports
  +-----------+-----------+

Copy code
|
| REST API / Axios
v
+-------------------------------+

ASP.NET 9 Web API Backend

- Authentication & JWT
- Village Management
- Resource Production
- Building Management
- Troop Management
- Troop Movements & Combat
- Combat Reports Generation
  +-----------+-------------------+

Copy code
|
v
+-------------------------------+

Database: PostgreSQL / SQL

- Users
- Villages
- VillageResources
- Buildings
- BuildingQueue
- TroopTypes
- VillageTroops
- TroopMovements
- MovementTroops
- CombatReports
  +-------------------------------+

Copy code

### Data Flow Notes:

- **Frontend → Backend:** REST API requests (GET/POST) for resources, buildings, troops, and attacks.
- **Backend → Database:** All game logic and state updates are performed server-side.
- **Backend → Frontend:** Returns updated data; optional real-time updates via SignalR.
- **Combat & Resources:** Computed using timestamps; results stored in `CombatReports` and `VillageResources`.

---

+-----------------------------------+
| Phase 1: MVP |
+-----------------------------------+
| - User Authentication |
| - Single Village |
| - Resource Management (Wood, Clay,|
| Iron, Crop) |
| - Buildings & Building Queue |
| - Troop Management & Training |
+-----------------------------------+
|
v
+-----------------------------------+
| Phase 2: Core Game |
+-----------------------------------+
| - Multiple Villages per Player |
| - Village Coordinates / Map |
| - Troop Movements & Combat |
| - Battle Reports |
| - Frontend UI: Map, Village, Troops|
+-----------------------------------+
|
v
+-----------------------------------+
| Phase 3: Advanced Features |
+-----------------------------------+
| - Alliances & Diplomacy |
| - Trading & Marketplace |
| - Heroes / Special Units |
| - Events & Quests |
| - Optional: Real-time Updates via |
| SignalR |
| - Notifications (Completed Constructions, |
| Troop Arrivals) |
