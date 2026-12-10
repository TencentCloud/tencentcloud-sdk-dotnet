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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class DescribeVariableRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// app_id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// variable_id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VariableId")]
        public string VariableId{ get; set; }

        /// <summary>
        /// module_type。枚举值: 1:环境参数, 2:应用参数, 3:系统参数, -1:所有参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleType")]
        public long? ModuleType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "VariableId", this.VariableId);
            this.SetParamSimple(map, prefix + "ModuleType", this.ModuleType);
        }
    }
}

