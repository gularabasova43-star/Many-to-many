//let loadMore = document.querySelector('.load-more');

//loadMore.addEventListener('click', function () {

//    let htmlProductCount = document.querySelectorAll(".load-products .product").length;
//    let dbProductCount = document.querySelector(".load-products .product-count").value;
//    //console.log(dbProductCount);
//    //console.log(productCount);
//    fetch(`Home/LoadMore?skip=${htmlProductCount}`)
//        .then(response => response.text())
//        .then(response => {
//            let parent = document.querySelector(".load-products");
//            parent.innerHTML += response;

//          htmlProductCount = document.querySelectorAll(".load-products .product").length;

//            if (htmlProductCount == dbProductCount) {
//                this.style.display = 'none';
//            }
//        });
//});



var deleteButtons = document.querySelectorAll(".delete-btn");

deleteButtons.forEach(btn =>  {
    btn.addEventListener("click", function (e) {
        var tagId = this.getAttribute("tagId");
        var productId = this.getAttribute("productId");


        const swalWithBootstrapButtons = Swal.mixin({
            customClass: {
                confirmButton: "btn btn-success",
                cancelButton: "btn btn-danger"
            },
            buttonsStyling: false
        });
        swalWithBootstrapButtons.fire({
            title: "Are you sure?",
            text: "You won't be able to revert this!",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Yes, delete it!",
            cancelButtonText: "No, cancel!",
            reverseButtons: true
        }).then((result) => {
            if (result.isConfirmed) {
                fetch(`Admin/Product/DeleteTag?id=${encoreURIComponent(tagId)}&productId=${encoreURIComponent(productId)}`, {
                    method: "GET",
                    headers: {
                        "Accept": "application/json",
                        "X-Requested-With": "XMLHttpRequest"
                    }
                    })

                    .then(async response => {                        

                        const contentType = response.headers.get("content-type") ?? "";

                        if (contentType.includes("application/json")) {
                            return await response.json();
                        }

                        const text = await response.text();
                        if (!response.ok) throw new Error(text || `Request failed with status ${response.status}`);

                        return text;
                    })
                    .then(result => {
                        console.log("Server result:", result);

                        var tags = document.querySelector(`.tag-list`);
                        tags.innerHTML += `<option value="${result.id}">${result.name}</option>`;
                        btn.parentElement.remove();
                    })
                    .catch(err => {
                        console.error(err);
                        swalWithBootstrapButtons.fire({
                            title: "Error",
                            text: err.message || "Request failed. ",
                            icon: "error"
                        })                                           
                    });
              
            } else if (

                result.dismiss === Swal.DismissReason.cancel
            ) {
                swalWithBootstrapButtons.fire({
                    title: "Cancelled",
                    text: "Your imaginary file is safe :)",
                    icon: "error"
                });
            }
        });

        
    })
});

    



//let addBtn = document.querySelectorAll(".btn-primary");

//addBtn.forEach(btn => {
//    btn.addEventListener("click", function (e) {
//        e.preventDefault();

//        let id = this.getAttribute("product-id");

//        fetch(`/Basket/Add?id=${id}`, {
//            method: "POST"
//        })
//            .then(res => {
//                if (res.ok) {
//                    console.log("Product added to basket");
//                }
//            });
//    });
//});
