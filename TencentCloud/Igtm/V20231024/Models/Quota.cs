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

namespace TencentCloud.Igtm.V20231024.Models
{
    using System.Collections.Generic;

    public class Quota : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 探测任务配额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskQuota")]
        public ulong? TaskQuota{ get; set; }

        /// <summary>
        /// 地址池配额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PoolQuota")]
        public ulong? PoolQuota{ get; set; }

        /// <summary>
        /// 地址配额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressQuota")]
        public ulong? AddressQuota{ get; set; }

        /// <summary>
        /// 探点资源数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorQuota")]
        public ulong? MonitorQuota{ get; set; }

        /// <summary>
        /// 消息资源数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MessageQuota")]
        public ulong? MessageQuota{ get; set; }

        /// <summary>
        /// 已使用探测任务数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedTaskQuota")]
        public ulong? UsedTaskQuota{ get; set; }

        /// <summary>
        /// 已使用体验实例数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedFreeInstanceNum")]
        public ulong? UsedFreeInstanceNum{ get; set; }

        /// <summary>
        /// 已使用付费实例
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedBillInstanceNum")]
        public ulong? UsedBillInstanceNum{ get; set; }

        /// <summary>
        /// 体验套餐总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FreePackageNum")]
        public ulong? FreePackageNum{ get; set; }

        /// <summary>
        /// 已使用付费套餐数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedBillPackageNum")]
        public ulong? UsedBillPackageNum{ get; set; }

        /// <summary>
        /// 付费套餐总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillPackageNum")]
        public ulong? BillPackageNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskQuota", this.TaskQuota);
            this.SetParamSimple(map, prefix + "PoolQuota", this.PoolQuota);
            this.SetParamSimple(map, prefix + "AddressQuota", this.AddressQuota);
            this.SetParamSimple(map, prefix + "MonitorQuota", this.MonitorQuota);
            this.SetParamSimple(map, prefix + "MessageQuota", this.MessageQuota);
            this.SetParamSimple(map, prefix + "UsedTaskQuota", this.UsedTaskQuota);
            this.SetParamSimple(map, prefix + "UsedFreeInstanceNum", this.UsedFreeInstanceNum);
            this.SetParamSimple(map, prefix + "UsedBillInstanceNum", this.UsedBillInstanceNum);
            this.SetParamSimple(map, prefix + "FreePackageNum", this.FreePackageNum);
            this.SetParamSimple(map, prefix + "UsedBillPackageNum", this.UsedBillPackageNum);
            this.SetParamSimple(map, prefix + "BillPackageNum", this.BillPackageNum);
        }
    }
}

