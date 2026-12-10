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

    public class CNAPIGwMCPToolParam : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>名字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>参数类型</p><p>枚举值：</p><ul><li>string： 字符串</li><li>number： 数字</li><li>boolean： 布尔</li><li>array： 数组</li><li>object： 对象</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Required")]
        public bool? Required{ get; set; }

        /// <summary>
        /// <p>位置</p><p>枚举值：</p><ul><li>query： query</li><li>path： query</li><li>header： header</li><li>body： body</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Position")]
        public string Position{ get; set; }

        /// <summary>
        /// <p>描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>默认值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Default")]
        public string Default{ get; set; }

        /// <summary>
        /// <p>数组子项</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Items")]
        public CNAPIGwMCPToolParam Items{ get; set; }

        /// <summary>
        /// <p>对象属性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Properties")]
        public CNAPIGwMCPToolParam[] Properties{ get; set; }

        /// <summary>
        /// <p>转发到后端的名称</p><p>不填则使用原始名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackendName")]
        public string BackendName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Required", this.Required);
            this.SetParamSimple(map, prefix + "Position", this.Position);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Default", this.Default);
            this.SetParamObj(map, prefix + "Items.", this.Items);
            this.SetParamArrayObj(map, prefix + "Properties.", this.Properties);
            this.SetParamSimple(map, prefix + "BackendName", this.BackendName);
        }
    }
}

