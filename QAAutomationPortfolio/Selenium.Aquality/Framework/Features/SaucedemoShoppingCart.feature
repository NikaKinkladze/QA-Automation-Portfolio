@cart
Feature: ShoppingCart

@sauceDemo @smoke @positive
Scenario: Add a single item to cart and verify badge count
	When I log in with "standard_user" and "secret_sauce"
	Then I should see the inventory page
	When I add "Sauce Labs Backpack" to the cart
	Then the cart badge count should be 1

@sauceDemo @positive
Scenario: Add multiple items to cart and verify badge count
	When I log in with "standard_user" and "secret_sauce"
	Then I should see the inventory page
	When I add the following items to the cart:
	  | ProductName             |
	  | Sauce Labs Backpack     |
	  | Sauce Labs Bike Light   |
	  | Sauce Labs Bolt T-Shirt |
	Then the cart badge count should be 3

@sauceDemo @functional
Scenario: Remove item from cart and verify cart empties cleanly
	When I log in with "standard_user" and "secret_sauce"
	Then I should see the inventory page
	When I add "Sauce Labs Backpack" to the cart
	And I open the shopping cart and remove "Sauce Labs Backpack"
	Then the shopping cart should be empty