const API = "http://localhost:5188/api"; // matches your API run command

function showMessage(text, ok=true){
  $("#messages").text(text).attr("class", ok ? "ok" : "err");
}

async function loadBooks(){
  const search = $("#search").val();
  const url = search ? `${API}/books?search=${encodeURIComponent(search)}` : `${API}/books`;
  try{
    const books = await $.getJSON(url);
    const tbody = $("#booksTable tbody");
    tbody.empty();
    books.forEach(b => {
      const tr = $("<tr/>");
      tr.append(`<td>${b.title}</td>`);
      tr.append(`<td>${b.authorName}</td>`);
      tr.append(`<td>${b.year}</td>`);
      tr.append(`<td>${b.categoryName ?? ""}</td>`);
      tr.append(`<td>
        <a href="book-form.html?id=${b.id}">Edit</a>
        <button class="del" data-id="${b.id}">Delete</button>
      </td>`);
      tbody.append(tr);
    });
    showMessage(`${books.length} book(s) loaded.`);
  } catch(e){ showMessage("Failed to load books.", false); }
}

$(function(){
  $("#btnSearch").on("click", loadBooks);
  $("#booksTable").on("click", "button.del", async function(){
    const id = $(this).data("id");
    if (!confirm("Delete this book?")) return;
    try{
      await $.ajax({ url: `${API}/books/${id}`, method: "DELETE" });
      showMessage("Book deleted.");
      loadBooks();
    } catch(e){ showMessage("Delete failed.", false); }
  });
  loadBooks();
});
