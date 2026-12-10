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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class ModifyClusterStorageRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 集群新存储大小（单位G）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewStorageLimit")]
        public long? NewStorageLimit{ get; set; }

        /// <summary>
        /// 集群原存储大小（单位G）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldStorageLimit")]
        public long? OldStorageLimit{ get; set; }

        /// <summary>
        /// 交易模式 0-下单并支付 1-下单
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DealMode")]
        public long? DealMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "NewStorageLimit", this.NewStorageLimit);
            this.SetParamSimple(map, prefix + "OldStorageLimit", this.OldStorageLimit);
            this.SetParamSimple(map, prefix + "DealMode", this.DealMode);
        }
    }
}

