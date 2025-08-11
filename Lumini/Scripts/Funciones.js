function pasarEntreListas(listaOrigen, listaDestino){

    var cantElementoslistaOrigen = listaOrigen.options.length;
    var cantElementoslistaDestino = listaDestino.options.length;
    var arr = new Array();
    var c=0;
    var i=0;
    for(c = 0; c < cantElementoslistaOrigen ; c++){

		var op = listaOrigen.options[c];
		if (op.selected && op.value != ""){

		    var no = new Option();
			no.value = op.value;
			no.text = op.text;
			listaDestino.options.add(no);
			arr[i]=c;
			i++;
        }
	}
    for (c = 0; c < arr.length ; c++){
        listaOrigen.options.remove(arr[c]-c);
    }
}

function ConfirmacionEliminar(mensaje) {
    if (confirm(mensaje))
        return (true);
    return (false);
}

