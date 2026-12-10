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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class SmartOptimizerLifecyclePolicy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 生命周期启用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifecycleEnable")]
        public string LifecycleEnable{ get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Expiration")]
        public long? Expiration{ get; set; }

        /// <summary>
        /// 是否删表，该字段废弃已使用，用TableExpiration策略替代
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DropTable")]
        [System.Obsolete]
        public bool? DropTable{ get; set; }

        /// <summary>
        /// 过期字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiredField")]
        public string ExpiredField{ get; set; }

        /// <summary>
        /// 过期字段格式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiredFieldFormat")]
        public string ExpiredFieldFormat{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LifecycleEnable", this.LifecycleEnable);
            this.SetParamSimple(map, prefix + "Expiration", this.Expiration);
            this.SetParamSimple(map, prefix + "DropTable", this.DropTable);
            this.SetParamSimple(map, prefix + "ExpiredField", this.ExpiredField);
            this.SetParamSimple(map, prefix + "ExpiredFieldFormat", this.ExpiredFieldFormat);
        }
    }
}

