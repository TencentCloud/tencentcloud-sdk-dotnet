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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class CreateReadOnlyDBInstanceResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>订单号列表。每个实例对应一个订单号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DealNames")]
        public string[] DealNames{ get; set; }

        /// <summary>
        /// <p>冻结流水号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillId")]
        public string BillId{ get; set; }

        /// <summary>
        /// <p>创建成功的实例ID集合，只在后付费情景下有返回值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBInstanceIdSet")]
        public string[] DBInstanceIdSet{ get; set; }

        /// <summary>
        /// <p>入参有BillingParameters值时，出参才有值，值为商品下单的参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingParameters")]
        public string BillingParameters{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "DealNames.", this.DealNames);
            this.SetParamSimple(map, prefix + "BillId", this.BillId);
            this.SetParamArraySimple(map, prefix + "DBInstanceIdSet.", this.DBInstanceIdSet);
            this.SetParamSimple(map, prefix + "BillingParameters", this.BillingParameters);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

