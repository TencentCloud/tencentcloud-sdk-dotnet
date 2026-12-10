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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class DeleteResourceFilesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 项目id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// 使用状态， 为ture 判断资源的使用状态，如果使用中则不能删除
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseStatus")]
        public bool? UseStatus{ get; set; }

        /// <summary>
        /// 资源id列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceIds")]
        public string[] ResourceIds{ get; set; }

        /// <summary>
        /// 需要删除的资源路径列表 即资源管理中的目录结构
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilePaths")]
        public string[] FilePaths{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "UseStatus", this.UseStatus);
            this.SetParamArraySimple(map, prefix + "ResourceIds.", this.ResourceIds);
            this.SetParamArraySimple(map, prefix + "FilePaths.", this.FilePaths);
        }
    }
}

