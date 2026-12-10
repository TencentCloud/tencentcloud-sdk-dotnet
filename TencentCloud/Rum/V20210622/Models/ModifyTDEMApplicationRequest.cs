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

namespace TencentCloud.Rum.V20210622.Models
{
    using System.Collections.Generic;

    public class ModifyTDEMApplicationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>应用 ID（必填）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// <p>应用名称（可选）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>应用描述（可选）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desc")]
        public string Desc{ get; set; }

        /// <summary>
        /// <p>是否排除已忽略错误</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeIgnoredErrors")]
        public bool? ExcludeIgnoredErrors{ get; set; }

        /// <summary>
        /// <p>APM 实例 ID 列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApmInstanceIds")]
        public string[] ApmInstanceIds{ get; set; }

        /// <summary>
        /// <p>apm实例绑定，传空数组则认为解绑</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApmBindings")]
        public TDEMApmBinding[] ApmBindings{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Desc", this.Desc);
            this.SetParamSimple(map, prefix + "ExcludeIgnoredErrors", this.ExcludeIgnoredErrors);
            this.SetParamArraySimple(map, prefix + "ApmInstanceIds.", this.ApmInstanceIds);
            this.SetParamArrayObj(map, prefix + "ApmBindings.", this.ApmBindings);
        }
    }
}

