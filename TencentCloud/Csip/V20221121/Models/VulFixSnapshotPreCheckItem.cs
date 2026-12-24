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

    public class VulFixSnapshotPreCheckItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 主机实例ID
        /// 参数格式：形如lhins-xxxxxxxx
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 主机名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineName")]
        public string MachineName{ get; set; }

        /// <summary>
        /// 主机地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 快照异常原因码
        /// 枚举值：
        /// SNAPSHOT_QUOTA_EXHAUSTED：快照配额已用满
        /// SNAPSHOT_QUOTA_INSUFFICIENT：剩余配额不足以覆盖本次任务
        /// SNAPSHOT_BUNDLE_NOT_SUPPORTED：当前实例套餐不支持创建快照
        /// SNAPSHOT_CHECK_FAILED：快照可用性检查失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReasonCode")]
        public string ReasonCode{ get; set; }

        /// <summary>
        /// 快照异常原因描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReasonMessage")]
        public string ReasonMessage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "MachineName", this.MachineName);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "ReasonCode", this.ReasonCode);
            this.SetParamSimple(map, prefix + "ReasonMessage", this.ReasonMessage);
        }
    }
}

