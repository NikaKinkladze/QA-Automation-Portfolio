@authentication
Feature: UserAuthentication

@sauceDemo @smoke @positive
Scenario: Login with valid credentials on SauceDemo
	When I log in with "standard_user" and "secret_sauce"
	Then I should see the inventory page

@sauceDemo @smoke @negative
Scenario: Login with invalid username on SauceDemo
	When I log in with "invalid_user" and "secret_sauce"
	Then I should see error message "Epic sadface: Username and password do not match any user in this service"

@sauceDemo @smoke @negative
Scenario: Login with invalid password on SauceDemo
	When I log in with "standard_user" and "invalid_password"
	Then I should see error message "Epic sadface: Username and password do not match any user in this service"