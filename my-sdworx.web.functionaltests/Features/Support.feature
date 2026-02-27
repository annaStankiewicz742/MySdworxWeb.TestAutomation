Feature: Support

@smoke @support @professional
Scenario: A professional persona I have access to my support form
    When Privacy Settings shown I accept it
	When I log in as "<userType>" user
	Then I should be successfully logged in
	When I handle any modal dialogs
	And I set "<language>" language

	#Then I set language ENG
	#And  All dialogbox closed
	When I click Need Help button
	Then I see Support form with options I need help for and I need help with
	Examples:
	| userType  | url              | profile type | language |
	| TestUser4 | /portal/company/ | Professional | English  |

	#Scenario: A professional persona I have access to my support form
	#When I log in as "<userType>" user
	#Then I should be successfully logged in
	##Then I set language ENG
	#And  All dialogbox closed
	#When I click Need Help button
	#Then I see Support form with options I need help for and I need help with
	#Examples:
	#| userType  | url              | profile type |
	#| TestUser4 | /portal/company/ | Professional |
