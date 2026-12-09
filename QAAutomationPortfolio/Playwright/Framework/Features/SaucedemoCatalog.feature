@catalog @sorting
Feature: CatalogSorting

@sauceDemo @data-driven
Scenario Outline: Sort products by Price and Name
	When I log in with "standard_user" and "secret_sauce"
	Then I should see the inventory page
	When I sort products by "<sortOption>"
	Then products should be sorted by "<sortOption>"

	Examples:
	  | sortOption          |
	  | Price (low to high) |
	  | Price (high to low) |
	  | Name (A to Z)       |
	  | Name (Z to A)       |