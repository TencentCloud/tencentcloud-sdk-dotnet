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

namespace TencentCloud.Oceanus.V20190422.Models
{
    using System.Collections.Generic;

    public class ResourceRefDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资源id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// 资源版本，-1表示使用最新版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public long? Version{ get; set; }

        /// <summary>
        /// 资源名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 1: 主资源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// 1: 系统内置资源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemProvide")]
        public long? SystemProvide{ get; set; }

        /// <summary>
        /// Connector
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Connector")]
        public string Connector{ get; set; }

        /// <summary>
        /// Connector版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectorVersion")]
        public string ConnectorVersion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "SystemProvide", this.SystemProvide);
            this.SetParamSimple(map, prefix + "Connector", this.Connector);
            this.SetParamSimple(map, prefix + "ConnectorVersion", this.ConnectorVersion);
        }
    }
}

