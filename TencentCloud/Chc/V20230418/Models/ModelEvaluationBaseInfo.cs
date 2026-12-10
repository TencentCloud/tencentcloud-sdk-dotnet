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

namespace TencentCloud.Chc.V20230418.Models
{
    using System.Collections.Generic;

    public class ModelEvaluationBaseInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 客户名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerName")]
        public string CustomerName{ get; set; }

        /// <summary>
        /// server 服务器  netDevice 网络设备
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceType")]
        public string DeviceType{ get; set; }

        /// <summary>
        /// 园区名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CampusName")]
        public string CampusName{ get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CustomerName", this.CustomerName);
            this.SetParamSimple(map, prefix + "DeviceType", this.DeviceType);
            this.SetParamSimple(map, prefix + "CampusName", this.CampusName);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
        }
    }
}

