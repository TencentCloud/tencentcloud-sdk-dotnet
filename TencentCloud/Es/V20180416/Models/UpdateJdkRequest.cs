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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class UpdateJdkRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ES实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Jdk类型，支持kona和oracle
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Jdk")]
        public string Jdk{ get; set; }

        /// <summary>
        /// Gc类型，支持g1和cms
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gc")]
        public string Gc{ get; set; }

        /// <summary>
        /// 是否强制重启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForceRestart")]
        public bool? ForceRestart{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Jdk", this.Jdk);
            this.SetParamSimple(map, prefix + "Gc", this.Gc);
            this.SetParamSimple(map, prefix + "ForceRestart", this.ForceRestart);
        }
    }
}

