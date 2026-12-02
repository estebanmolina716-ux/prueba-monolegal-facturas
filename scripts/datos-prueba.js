use("monolegal");

db.clientes.deleteMany({});
db.facturas.deleteMany({});

db.clientes.insertMany([
  { _id: "cli-001", nombre: "Ana Gómez",      email: "ana.gomez@ejemplo.com" },
  { _id: "cli-002", nombre: "Carlos Pérez",   email: "carlos.perez@ejemplo.com" },
  { _id: "cli-003", nombre: "Laura Martínez", email: "laura.martinez@ejemplo.com" }
]);

db.facturas.insertMany([
  { _id: "fac-001", clienteId: "cli-001", numero: "FAC-001", valor: NumberDecimal("150000"), fechaVencimiento: ISODate("2026-10-15"), estado: "primerrecordatorio" },
  { _id: "fac-002", clienteId: "cli-001", numero: "FAC-002", valor: NumberDecimal("89000"),  fechaVencimiento: ISODate("2026-09-30"), estado: "segundorecordatorio" },
  { _id: "fac-003", clienteId: "cli-002", numero: "FAC-003", valor: NumberDecimal("230000"), fechaVencimiento: ISODate("2026-10-20"), estado: "primerrecordatorio" },
  { _id: "fac-004", clienteId: "cli-002", numero: "FAC-004", valor: NumberDecimal("45000"),  fechaVencimiento: ISODate("2026-08-31"), estado: "desactivado" },
  { _id: "fac-005", clienteId: "cli-003", numero: "FAC-005", valor: NumberDecimal("120000"), fechaVencimiento: ISODate("2026-09-15"), estado: "segundorecordatorio" },
  { _id: "fac-006", clienteId: "cli-003", numero: "FAC-006", valor: NumberDecimal("310000"), fechaVencimiento: ISODate("2026-11-05"), estado: "primerrecordatorio" }
]);

print("clientes: " + db.clientes.countDocuments());
print("facturas: " + db.facturas.countDocuments());