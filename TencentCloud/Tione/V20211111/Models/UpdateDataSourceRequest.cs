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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class UpdateDataSourceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>TI工作空间ID</p><p>使用非默认空间必须填写工作空间ID，使用默认空间无需填写工作空间ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TiProjectId")]
        public string TiProjectId{ get; set; }

        /// <summary>
        /// <p>数据源ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>数据源名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>数据源权限，取值有RW RO</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Permission")]
        public string Permission{ get; set; }

        /// <summary>
        /// <p>数据源挂载配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountConfigure")]
        public MountConfigureInfo MountConfigure{ get; set; }

        /// <summary>
        /// <p>挂载数据源时默认填充的容器内路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerPath")]
        public string ContainerPath{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TiProjectId", this.TiProjectId);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Permission", this.Permission);
            this.SetParamObj(map, prefix + "MountConfigure.", this.MountConfigure);
            this.SetParamSimple(map, prefix + "ContainerPath", this.ContainerPath);
        }
    }
}

