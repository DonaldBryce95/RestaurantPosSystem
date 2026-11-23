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
    const token = localStorage.getItem("token")
    try
    {
      const response = await fetch('http://localhost:5056/api/tables', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${token}`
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
      const token = localStorage.getItem("token")
      try
      {
        const response = await fetch('http://localhost:5056/api/tables', {
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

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
    <div className="floor-plan-page" onClick={() => setSelectedTableId(null)}>
      <div className='floor-plan-header'>
        <h1>Floor Plan</h1>
      </div>

      {tableError && <p>{tableError}</p>}

      <div className="floor-plan-container">
        <div className="four-seater-row">
          {tables.filter(table => table.capacity === 4).map(table => (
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

        <div className="six-seater-row">
          {tables.filter(table => table.capacity === 6).map(table => (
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

        <div className="two-seater-row">
          {tables.filter(table => table.capacity === 2).map(table => (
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
    </div>
  )
}

export default FloorPlan