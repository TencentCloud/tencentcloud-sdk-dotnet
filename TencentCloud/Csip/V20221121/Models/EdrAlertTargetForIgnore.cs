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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class EdrAlertTargetForIgnore : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 告警主键ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// 告警所属账号ID（跨账号，前端必传）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// 告警唯一标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertId")]
        public string AlertId{ get; set; }

        /// <summary>
        /// 主机UUID（可选）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuid")]
        public string Quuid{ get; set; }

        /// <summary>
        /// 实例ID（可选，用于白名单删除）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "AlertId", this.AlertId);
            this.SetParamSimple(map, prefix + "Quuid", this.Quuid);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
        }
    }
}

