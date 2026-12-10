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

namespace TencentCloud.Lighthouse.V20200324.Models
{
    using System.Collections.Generic;

    public class InstanceReturnable : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 实例是否可退还。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsReturnable")]
        public bool? IsReturnable{ get; set; }

        /// <summary>
        /// 实例退还失败错误码。取值:
        /// 0: 可以退还
        /// 1: 资源已退货。
        /// 2: 资源已到期
        /// 3: 资源购买超过5天不支持退款
        /// 4: 非预付费资源不支持退款
        /// 8: 退货数量超出限额
        /// 9: 涉及活动订单不支持退款
        /// 10: 资源不支持自助退，请走工单退款
        /// 11: 涉及推广奖励渠道订单，请提工单咨询
        /// 12: 根据业务侧产品规定，该资源不允许退款
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReturnFailCode")]
        public long? ReturnFailCode{ get; set; }

        /// <summary>
        /// 实例退还失败错误信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReturnFailMessage")]
        public string ReturnFailMessage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "IsReturnable", this.IsReturnable);
            this.SetParamSimple(map, prefix + "ReturnFailCode", this.ReturnFailCode);
            this.SetParamSimple(map, prefix + "ReturnFailMessage", this.ReturnFailMessage);
        }
    }
}

