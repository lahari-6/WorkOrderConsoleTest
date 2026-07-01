using System;
using System.Data;
using WorkOrderApp.Core.BusinessLogic;
using WorkOrderApp.Core.DataAccess;
using WorkOrderApp.Core.Models;

class Program
{
    static void Main()
    {
        WorkOrderDAL dal = new WorkOrderDAL();
        WorkOrderManager manager = new WorkOrderManager();

        manager.StatusChanged += (sender, e) =>
        {
            Console.WriteLine($"[LOG] WorkOrder {e.WorkOrderId} changed from {e.OldStatus} to {e.NewStatus}");
            dal.UpdateStatus(e.WorkOrderId, e.NewStatus);
            dal.InsertStatusHistory(e.WorkOrderId, e.OldStatus, e.NewStatus);
        };

        var allOrders = dal.GetAllWorkOrders();
        Console.WriteLine("\n--- All Work Orders ---");
        foreach (var wo in allOrders)
        {
            Console.WriteLine(wo.GetSummary());
        }

        if (allOrders.Count > 0)
        {
            var wo = allOrders[0]; // currently "In Progress" from Step 5

            try
            {
                // VALID move: In Progress -> Completed
                manager.ChangeStatus(wo, "Completed");
                Console.WriteLine("Status updated successfully.");
            }
            catch (InvalidStatusTransitionException ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}");
            }

            try
            {
                // INVALID move: Completed -> Planned (going backward, should throw)
                manager.ChangeStatus(wo, "Planned");
            }
            catch (InvalidStatusTransitionException ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}");
            }
        }
        var disconnectedTable = dal.GetAllWorkOrdersDisconnected();
        Console.WriteLine("\n--- Disconnected Mode Results ---");
        foreach (DataRow row in disconnectedTable.Rows)
        {
            Console.WriteLine($"ID: {row["WorkOrderId"]}, ProductId: {row["ProductId"]}, Qty: {row["Quantity"]}, Status: {row["Status"]}, Due: {row["DueDate"]}");
        } Console.WriteLine();
        ProductDAL productDal = new ProductDAL();

        Product newProduct = new Product
        {
            ProductName = "Steel Rod",
            UnitOfMeasure = "pcs"
        };
        productDal.InsertProduct(newProduct);
        Console.WriteLine("\nInserted new product.");

        var allProducts = productDal.GetAllProducts();
        Console.WriteLine("--- All Products ---");
        foreach (var p in allProducts)
        {
            Console.WriteLine($"ID: {p.ProductId}, Name: {p.ProductName}, Unit: {p.UnitOfMeasure}");
        }
        MachineDAL machineDal = new MachineDAL();
        Machine newMachine = new Machine
        {
            MachineName = "Lathe",
            Status = "Idle"
        };
        machineDal.InsertMachine(newMachine);
        Console.WriteLine("\nInserted new machine.");

        var allMachines = machineDal.GetAllMachines();
        Console.WriteLine("--- All Machines ---");
        foreach (var m in allMachines)
        {
            Console.WriteLine($"ID: {m.MachineId}, Name: {m.MachineName}, Status: {m.Status}");
        }



    }
}