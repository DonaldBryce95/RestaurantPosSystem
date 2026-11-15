import './RestaurantTable.css'

type RestaurantTableProps = {
  tableId: number;
  capacity: number;
  tableStatus: number;
  onClick: () => void;
  selectedTableId: number | null;
  onAssign: () => void;
  onViewMenu: () => void;
};

function RestaurantTable({ tableId, capacity, tableStatus, onClick, selectedTableId, onAssign, onViewMenu}: RestaurantTableProps) {

  const tableColor = tableStatus === 0 ? "available" : "occupied";
  return (
    <div className="table-layout" onClick={onClick}>
      <div className="chair chair-top"></div>
      <div className="chair chair-right"></div>
      <div className="chair chair-bottom"></div>
      <div className="chair chair-left"></div>

      <div className={`table-round ${tableColor}`}>
        <span>Table {tableId}</span>
        <span>{capacity} Seats</span>
      </div>

      {selectedTableId === tableId && tableStatus === 0 && (
        <div className="table-popup">
          <button onClick={(event) => {
            event.stopPropagation();
            onAssign();
            }}>
            Assign Table
          </button>
        </div>
      )}

      {selectedTableId === tableId && tableStatus === 1 && (
        <div className="table-popup">
          <button onClick={(event) => {
            event.stopPropagation();
            onViewMenu();
            }}>
            View Menu
          </button>
        </div>
      )}
    </div>
  );
}

export default RestaurantTable;