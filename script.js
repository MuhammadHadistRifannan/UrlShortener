
const baseUrl = "http://localhost:5089/api/shorten";

async function generateShortUrl(url , shortCode){
    const res = await fetch(baseUrl , {
        method: "POST",
        headers: {
            "Content-Type" : "application/json"
        }   
        ,
        body: JSON.stringify({
            "url" : url,
            "shortcode" : shortCode
        })
    });

    const data = await res.json() 
    
   var urlShortText = document.getElementById("result"); 
   urlShortText.href = data.url;
   urlShortText.innerText = "http://localhost:5500/" + data.shortcode ?? null; 

   
}

async function fetchShortUrl(){
    const res = await fetch(baseUrl ,{
        method: "GET",
        headers: {
            "Content-Type" : "application/json"
        }
    });

    const data = await res.json();
    var urlShortText = document.getElementById("links");

    data.forEach(el => {
        var link = document.createElement("a");
        var wrapper = document.createElement("div");
        link.innerText = "http://localhost:5500/" + el.shortcode;
        link.href = el.url;
        urlShortText.append(link)        
        urlShortText.appendChild(wrapper)
    });
}

const form = document.getElementById("shortForm").onsubmit = async (e) => {
    e.preventDefault(); 
    const url = document.getElementById("url");
    const shortCode = document.getElementById("alias");

    await generateShortUrl(url.value , shortCode.value)
}

fetchShortUrl()