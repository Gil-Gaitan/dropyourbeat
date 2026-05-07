open Browser.Dom

let root = document.getElementById ("root")
let div = document.createElement ("div")
div.textContent <- "Hello from F#"
root.appendChild div |> ignore
