extends Resource
class_name RandomWeight

## This class is used to store weight data to pick an object (such as a packed scene)
## from a table. This is easily used with RandomNumberGenerator.rand_weighted()
## to pull an item from the table.

@export var object : Resource	## The object with the assigned weight
@export var weight : float		## The weight for randomly picking the object
