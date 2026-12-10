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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class DefaultKongRoute : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>服务名字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>服务ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// <p>HTTP Method</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Methods")]
        public string[] Methods{ get; set; }

        /// <summary>
        /// <p>Http Path</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Paths")]
        public string[] Paths{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamArraySimple(map, prefix + "Methods.", this.Methods);
            this.SetParamArraySimple(map, prefix + "Paths.", this.Paths);
        }
    }
}

