Feature: Language

A short summary of the feature

@smoke @language
Scenario: Change language selection
	When I handle any modal dialogs
	And Privacy Settings shown I accept it
	And I log in as "<userType>" user
	Then I should be successfully logged in
	When I handle any modal dialogs
	And I set "<language>" language
	Then I see "<dashboardMenuName>" in main menu
	When Page is refreshed
	Then I see "<dashboardMenuName>" in main menu

	

Examples:
	| userType  | language | dashboardMenuName |
	| TestUser1 | Italiano | Cruscotto         |
	| TestUser1 | English  | Dashboard         |




