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

namespace TencentCloud.Apigateway.V20180808.Models
{
    using System.Collections.Generic;

    public class ReqParameter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// API 的前端参数名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// API 的前端参数位置，如 header。目前支持 header、query、path。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Position")]
        public string Position{ get; set; }

        /// <summary>
        /// API 的前端参数类型，如 String、int。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// API 的前端参数默认值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultValue")]
        public string DefaultValue{ get; set; }

        /// <summary>
        /// API 的前端参数是否必填，True：表示必填，False：表示可选。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Required")]
        public bool? Required{ get; set; }

        /// <summary>
        /// API 的前端参数备注。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desc")]
        public string Desc{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Position", this.Position);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "DefaultValue", this.DefaultValue);
            this.SetParamSimple(map, prefix + "Required", this.Required);
            this.SetParamSimple(map, prefix + "Desc", this.Desc);
        }
    }
}

