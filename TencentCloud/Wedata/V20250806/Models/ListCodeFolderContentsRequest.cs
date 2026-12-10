/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class ListCodeFolderContentsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>项目ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>父文件夹path，例如/aaa/bbb/ccc，路径头需带斜杠，根目录传/</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentFolderPath")]
        public string ParentFolderPath{ get; set; }

        /// <summary>
        /// <p>文件夹名称/代码文件名称搜索</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// <p>只查询文件夹</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnlyFolderNode")]
        public bool? OnlyFolderNode{ get; set; }

        /// <summary>
        /// <p>是否只查询用户自己创建的代码文件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnlyUserSelfScript")]
        public bool? OnlyUserSelfScript{ get; set; }

        /// <summary>
        /// <p>是否只查询提交状态为提交成功的文件</p><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubmitStatusFilter")]
        public bool? SubmitStatusFilter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "ParentFolderPath", this.ParentFolderPath);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamSimple(map, prefix + "OnlyFolderNode", this.OnlyFolderNode);
            this.SetParamSimple(map, prefix + "OnlyUserSelfScript", this.OnlyUserSelfScript);
            this.SetParamSimple(map, prefix + "SubmitStatusFilter", this.SubmitStatusFilter);
        }
    }
}

