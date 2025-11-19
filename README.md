### Test Notes
### The initial assessment of the code indicates a few issues for me:
    - No dependancy injection is present
        - Solution: Add a constructor with dependancy injection for the data stores
    - The MakePayment method does too many things on its own.
        - Solution: Split out the business rules into seperate classes
    - Following the above, the switch case causes the method to be open for modification, which violates the Open/Close principle
        - Solution: Implement an interface for the business rules and implement a separate class for each rule.    
    - The datasource, AccountDataStore, is not currently interfaced, making it difficult to inject test accounts
        - Solution: Implement an interface to allow for better testibility
    - There are no AppSettings present, so the dataStoreType will not be defined
        - Solution: Create an App.Config file to store the values for this
    - Comments are lacking in the code and readibility suffers because of it
        - Solution: Add comments for clarity
    - There is no logging in the code
        - Solution: Add logging
    - Deciding which data store to use multiple times causes code to be duplicated
        - Solution: Implement a factory so that it can decide on creation which data store to use
    - Result object only included if it was successful or not, no indication if the amounts were correctly updated
        - Solution: Add the account object to the result object to be able to confirm amounts


### List of changes made
    - Split out the logic of the MakePayment method into seperate classes to simplify the method to only handling the payment itself.
    - Added an interface to allow for a single point of entry for the payment rules, allowing the creation of the CanProcess method that can dynamically handle the validation of payment types
    - Added an interface to the data store object to allow for abstraction and easier testing
    - Added an App.config to store the dataStoreType variable
    - Added testing for the various cases for MakePayment
    - Encapsulated the MakePayment logic in a try catch to allow for error handling
    - Added account data to the MakePayment result to confirm that the amounts have updated correctly

### Follow up tasks I would do if I had more time:
    - Add a composition root like a Startup.cws for the app to allow for proper setup and dependancy injection instead of having to make a concrete initialisation of the AccountDataStore and the PaymentRules.
    - Add an actual database table to be able to test the database interactions in the Unit tests.
    - Add logging to the app.
