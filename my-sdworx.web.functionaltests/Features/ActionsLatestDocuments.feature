Feature: Actions - latest documents

A short summary of the feature

@tag1
Scenario: As a user with salary access, I have quick action check latest documents
    When Privacy Settings shown I accept it
    And I log in as "<userType>" user
    When I handle any modal dialogs
    Then I should be successfully logged in
    Then I set language ENG

    Examples:
	| userType  |
	| TestUser2 |
