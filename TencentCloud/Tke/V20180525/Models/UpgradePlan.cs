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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class UpgradePlan : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 升级计划ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public long? ID{ get; set; }

        /// <summary>
        /// 集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterID")]
        public string ClusterID{ get; set; }

        /// <summary>
        /// 集群名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// 集群地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 预计开始时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlanedStartAt")]
        public string PlanedStartAt{ get; set; }

        /// <summary>
        /// 升级开始时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpgradeStartAt")]
        public string UpgradeStartAt{ get; set; }

        /// <summary>
        /// 升级结束时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpgradeEndAt")]
        public string UpgradeEndAt{ get; set; }

        /// <summary>
        /// 升级状态，包括以下状态值：
        /// - Pending：等待中
        /// - Processing：升级配置处理中
        /// - Running：升级中
        /// - Succeed：升级成功
        /// - Failed：升级失败
        /// - Cancelled：已取消
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 原因
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "ClusterID", this.ClusterID);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "PlanedStartAt", this.PlanedStartAt);
            this.SetParamSimple(map, prefix + "UpgradeStartAt", this.UpgradeStartAt);
            this.SetParamSimple(map, prefix + "UpgradeEndAt", this.UpgradeEndAt);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
        }
    }
}

