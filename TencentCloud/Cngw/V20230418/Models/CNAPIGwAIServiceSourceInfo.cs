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

    public class CNAPIGwAIServiceSourceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>服务来源实例id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>授权信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Auth")]
        public CNAPIGwAIServiceSourceAuth Auth{ get; set; }

        /// <summary>
        /// <p>地址列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Addresses")]
        public string[] Addresses{ get; set; }

        /// <summary>
        /// <p>地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamObj(map, prefix + "Auth.", this.Auth);
            this.SetParamArraySimple(map, prefix + "Addresses.", this.Addresses);
            this.SetParamSimple(map, prefix + "Region", this.Region);
        }
    }
}

