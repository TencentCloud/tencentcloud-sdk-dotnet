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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class ModelChatMediaInputInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>输入类型</p><p>枚举值：</p><ul><li>URL： Url输入</li><li>DATA： Base64输入</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>URL输入配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UrlInputInfo")]
        public ModelChatUrlInputInfo UrlInputInfo{ get; set; }

        /// <summary>
        /// <p>Base64输入配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataInputInfo")]
        public ModelChatDataInputInfo DataInputInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamObj(map, prefix + "UrlInputInfo.", this.UrlInputInfo);
            this.SetParamObj(map, prefix + "DataInputInfo.", this.DataInputInfo);
        }
    }
}

