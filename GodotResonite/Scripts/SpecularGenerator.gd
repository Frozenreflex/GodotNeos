@tool
extends EditorScript

var metallicShaderPath : String = "res://Materials/Shaders/PBS_Metallic"

var replaceTargets = {
	"render_mode specular_disabled;" : ""
}

# Control Shift X to Run
# Called when the script is executed (using File -> Run in Script Editor).
func _run():
	var specularShaderPath : String = metallicShaderPath.get_base_dir() + "/PBS_Specular"
	var dir = DirAccess.open("res://")
	dir.make_dir(specularShaderPath)
	
	var shaderFiles = list_files_in_directory(metallicShaderPath)
	
	for shaderFile in shaderFiles:
		if shaderFile.get_basename().begins_with("PBS") and shaderFile.get_extension() == "gdshader":
			var name = metallicShaderPath + '/' + shaderFile
			print("Converting " + name + "...")
			var shaderContent = read_file(name)
			
			# Replace targets
			for target in replaceTargets:
				shaderContent = shaderContent.replace(target, replaceTargets[target])
			
			# Modify the file name
			var newFileName = "PBSSpecular_" + shaderFile.get_basename().replace("PBS_", "") + ".gdshader"
			if (shaderFile.get_basename() == "PBS_Metallic"):
				newFileName = "PBS_Specular.gdshader"
			
			# Write the modified content to the specular shader path
			var newFilePath = specularShaderPath + "/" + newFileName
			write_file(newFilePath, shaderContent)
			print("Saved file as " + newFilePath)

func list_files_in_directory(path):
	var files = []
	var dir = DirAccess.open(path)
	dir.open(path)
	dir.list_dir_begin()

	while true:
		var file = dir.get_next()
		if file == "":
			break
		elif not file.begins_with("."):
			files.append(file)

	dir.list_dir_end()

	return files

func write_file(path, content):
	var file = FileAccess.open(path, FileAccess.WRITE)
	file.store_string(content)
	
func read_file(path):
	var file = FileAccess.open(path, FileAccess.READ)
	var content = file.get_as_text()
	return content
