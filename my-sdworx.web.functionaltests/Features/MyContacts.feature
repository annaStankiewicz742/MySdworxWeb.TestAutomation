Feature: MyContacts

A short summary of the feature
@smoke @professional @mycontacts
Scenario: A professional persona I have access to my contacts form
    When Privacy Settings shown I accept it
	When I log in as "<userType>" user
	Then I should be successfully logged in
	When I handle any modal dialogs
	When I click My contacts button
	Then I see My contacts form with contacts list
	Examples:
	| userType  | url              | profile type |
	| TestUser4 | /portal/company/ | Professional |
