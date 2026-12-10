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

namespace TencentCloud.Ccc.V20200210.Models
{
    using System.Collections.Generic;

    public class CarrierPrivilegeNumberApplicant : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public ulong? SdkAppId{ get; set; }

        /// <summary>
        /// 申请单Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicantId")]
        public ulong? ApplicantId{ get; set; }

        /// <summary>
        /// 主叫号码列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Callers")]
        public string[] Callers{ get; set; }

        /// <summary>
        /// 被叫号码列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Callees")]
        public string[] Callees{ get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 审批状态:1 待审核、2 通过、3 拒绝
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public long? State{ get; set; }

        /// <summary>
        /// 创建时间，unix时间戳(秒)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }

        /// <summary>
        /// 更新时间，unix时间戳(秒)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public long? UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "ApplicantId", this.ApplicantId);
            this.SetParamArraySimple(map, prefix + "Callers.", this.Callers);
            this.SetParamArraySimple(map, prefix + "Callees.", this.Callees);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

