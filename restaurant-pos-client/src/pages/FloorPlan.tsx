import './FloorPlan.css'
import RestaurantTable from '../components/RestaurantTable';
import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';

type Table = {
  tableId: number
  capacity: number
  tableStatus: number
}

function FloorPlan(){
  const [tables, setTables] = useState<Table[]>([]);
  const [tableError, setTableError] = useState("")
  const [selectedTableId, setSelectedTableId] = useState<number | null>(null);

  const navigate = useNavigate();

  const assignTable = async (tableId: number) => {
    setTableError("")
    try
    {
      const response = await fetch('http://localhost:5056/api/tables', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({
          tableId: tableId
        })
      });

      if(!response.ok)
      {
        console.log("Unable to assign table.");
        return
      }

      const data = await response.json()

      setTables(currentTables =>
      currentTables.map(table =>
        table.tableId === data.tableId
          ? { ...table, tableStatus: 1 }
          : table
        )
      );

      console.log(data)
    }
    catch
    {
      console.log("Unable to connect to server.");
    }
  }

  useEffect(() => {
    const getTables = async () => {
      setTableError("")
      try
      {
        const response = await fetch('http://localhost:5056/api/tables'      
        )

        if(!response.ok)
        {
          setTableError("Unable to fetch tables.")
          return
        }

        const data = await response.json()

        setTables(data)
      }
      catch
      {
        setTableError("Unable to connect to server.")
      }
    }
    getTables()
  }, []);
  return(
    <div className="floor-plan-page">
      <h1>Floor Plan</h1>

      {tableError && <p>{tableError}</p>}

      <div className="floor-plan-container">
        {tables.map(table => (
          <RestaurantTable
          key={table.tableId}
          tableId={table.tableId}
          capacity={table.capacity}
          tableStatus={table.tableStatus}
          selectedTableId={selectedTableId}
          onClick={() => setSelectedTableId(table.tableId)}
          onAssign={() => assignTable(table.tableId)}
          onViewMenu={() => navigate(`/menu/${table.tableId}`)}
          />
        ))}
      </div>
    </div>
  )
}

export default FloorPlan