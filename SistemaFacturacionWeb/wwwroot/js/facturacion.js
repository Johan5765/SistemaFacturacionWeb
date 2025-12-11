
    // normaliza una cadena numérica (quita símbolos, comas, espacios)
    function toNumber(str) {
        if (str === null || str === undefined) return 0;
        // si ya es número
        if (typeof str === "number" && !isNaN(str)) return str;
        // quitar cualquier carácter que no sea dígito, punto o signo menos
        let clean = String(str).replace(/[^\d\.\-]/g, "");
        let n = parseFloat(clean);
        return isNaN(n) ? 0 : n;
    }

    function formatea(n) {
        return n.toFixed(2);
    }

    function agregarProducto(id, nombre, precio, stockDisponible) {
        let cantidadEl = document.getElementById("cantidad_" + id);
        let cantidad = parseInt(cantidadEl ? cantidadEl.value : 0);

        if (!cantidad || cantidad < 1) {
            alert("Ingrese una cantidad válida");
            return;
        }

        // VALIDACIÓN DE STOCK ANTES DE AGREGAR
        if (cantidad > stockDisponible) {
            alert(`No hay suficiente stock. Disponible: ${stockDisponible}`);
            return;
        }

        // convertir precio a número seguro
        precio = toNumber(precio);
        let subtotal = precio * cantidad;

        // crear fila con atributos data para facilitar lectura
        let fila = document.createElement("tr");
        fila.setAttribute("data-id", id);
        fila.setAttribute("data-subtotal", subtotal);

        fila.innerHTML = `
            <td>${nombre}</td>
            <td>${cantidad}</td>
            <td>${formatea(precio)}</td>
            <td class="cell-subtotal">${formatea(subtotal)}</td>
            <td>
                <button type="button" class="btn btn-danger btn-sm" onclick="eliminarFila(this)">X</button>
            </td>
        `;

        document.querySelector("#tablaProductos tbody").appendChild(fila);

        // añadir inputs ocultos agrupados dentro de un contenedor por producto
        let index = document.querySelectorAll(".producto-hidden-container").length;

        let cont = document.createElement("div");
        cont.className = "producto-hidden-container";
        cont.setAttribute("data-id", id);
        cont.innerHTML = `
            <input type="hidden" class="producto-hidden" name="ProductoID[${index}]" value="${id}" />
            <input type="hidden" class="cantidad-hidden" name="Cantidad[${index}]" value="${cantidad}" />
        `;
        document.getElementById("inputsOcultos").appendChild(cont);

        // recalcular total sumando subtotales válidos
        recalcularTotal();
    }


    function reindexarInputs() {
        let productos = document.querySelectorAll(".producto-hidden-container");
        productos.forEach((container, i) => {
            let prod = container.querySelector(".producto-hidden");
            let cant = container.querySelector(".cantidad-hidden");
            if (prod) prod.name = `ProductoID[${i}]`;
            if (cant) cant.name = `Cantidad[${i}]`;
        });
    }

        function recalcularTotal() {
        let subtotal = 0;

        document.querySelectorAll("#tablaProductos tbody tr").forEach(tr => {
            let cell = tr.querySelector(".cell-subtotal");
            let subtotalText = cell ? cell.textContent : tr.getAttribute("data-subtotal");
            subtotal += toNumber(subtotalText);
        });

        // Subtotal
        document.getElementById("subtotalGeneral").innerText = subtotal.toFixed(2);

        // Impuestos 18%
        let impuestos = subtotal * 0.18;
        document.getElementById("impuestosGeneral").innerText = impuestos.toFixed(2);

        // Total general
        let total = subtotal + impuestos;
        document.getElementById("totalGeneral").innerText = total.toFixed(2);
    }

    function filtrarProductos() {
        let texto = document.getElementById("buscadorProductos").value.toLowerCase().trim();

        document.querySelectorAll(".producto-card").forEach(card => {
            let nombre = card.querySelector(".card-title").innerText.toLowerCase();
            card.style.display = nombre.includes(texto) ? "block" : "none";
        });
    }
    function filtrarClientes() {
        let texto = document.getElementById("buscarCliente").value.toLowerCase().trim();
        let contenedor = document.getElementById("listaClientes");

        if (texto.length === 0) {
            contenedor.style.display = "none";
            contenedor.innerHTML = "";
            return;
        }

        let filtrados = clientes.filter(c =>
            c.nombre.toLowerCase().includes(texto)
        );

        if (filtrados.length === 0) {
            contenedor.innerHTML = "<div style='padding:5px'>No encontrado</div>";
            contenedor.style.display = "block";
            return;
        }

        contenedor.innerHTML = filtrados
            .map(c => `<div onclick="seleccionarCliente('${c.id}', '${c.nombre}')"
                            style="padding:8px; cursor:pointer;">
                            ${c.nombre}
                       </div>`)
            .join("");

        contenedor.style.display = "block";
    }

    function seleccionarCliente(id, nombre) {
        document.getElementById("buscarCliente").value = nombre;
        document.getElementById("clienteID").value = id;

        document.getElementById("listaClientes").style.display = "none";
    }
        document.getElementById("buscarCliente").addEventListener("blur", function () {
        let texto = this.value.toLowerCase().trim();
        if (texto.length === 0) return;

        let cliente = clientes.find(c => c.nombre.toLowerCase() === texto);
        if (cliente) {
            seleccionarCliente(cliente.id, cliente.nombre);
        }
    });




    // inicializar total en 0.00 al cargar (evita strings vacíos)
    document.addEventListener("DOMContentLoaded", function () {
        let totalElement = document.getElementById("totalGeneral");
        if (totalElement && !totalElement.innerText.trim()) totalElement.innerText = "0.00";
    });
        function validarFactura() {
        let clienteID = document.getElementById("clienteID").value;

        if (!clienteID) {
            alert("Debe seleccionar un cliente antes de generar la factura.");
            return false; // evita que se envíe
        }

        let productos = document.querySelectorAll(".producto-hidden-container");

        if (productos.length === 0) {
            alert("Debe agregar al menos un producto a la factura.");
            return false;
        }

        return true; // permite enviar si todo está bien
    }


    document.addEventListener("keydown", function (e) {
        // Evita submit al presionar Enter en inputs de texto o búsqueda
        if (e.key === "Enter" && (e.target.id === "buscadorProductos" || e.target.id === "buscarCliente")) {
            e.preventDefault();
        }
    });
