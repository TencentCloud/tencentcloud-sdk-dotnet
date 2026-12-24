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

    public class DescribeOrganizationAutoShareConfigResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 自动共享开关。true 表示已开启自动共享，false 表示未开启。未保存过配置时返回 false。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// 作为共享来源的订单账号 AppID。未保存过配置时返回当前账号的 AppID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAppID")]
        public long? OwnerAppID{ get; set; }

        /// <summary>
        /// 已保存的订单账号失效原因，空字符串表示正常或未保存过配置。
        /// 枚举值：
        /// OWNER_LEFT_ORGANIZATION：订单账号已退出集团
        /// OWNER_NOT_ADMIN：订单账号仍在集团内但不再是管理员或委派管理员
        /// 补充说明：失效期间自动共享暂停执行，原配置照常回显，需重新选择订单账号后保存。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerInvalidReason")]
        public string OwnerInvalidReason{ get; set; }

        /// <summary>
        /// 订单账号是否可管理全部集团成员。true 表示可管理全部成员，false 表示订单账号仅管理部分成员或已失效。
        /// 补充说明：OwnerInvalidReason 为空且本字段为 false 时，订单账号仅管理部分成员，自动共享仍按其管理范围执行，但再次保存前需重新选择可管理全部集团成员的订单账号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerManageAllMembers")]
        public bool? OwnerManageAllMembers{ get; set; }

        /// <summary>
        /// 自动共享的账号范围
        /// 枚举值：
        /// ALL：全部集团账号
        /// ADMIN：管理员和委派管理员
        /// 补充说明：未保存过配置时返回空字符串。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountScope")]
        public string AccountScope{ get; set; }

        /// <summary>
        /// 统一共享计费模块的自动共享配置，按模块枚举值升序返回，共 8 个，不包含 COS 审计。Enabled 区分该模块是否已开启自动共享。COS 审计共享请通过 ModifyCosAuditMonitorAccount 接口维护。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModuleList")]
        public AutoShareModule[] ModuleList{ get; set; }

        /// <summary>
        /// 可作为共享来源订单账号的账号信息列表，取当前集团管理员和委派管理员中，当前账号自身或其管理范围内的账号。仅管理部分成员的委派管理员同样返回，通过 ManageAllMembers 区分，该类账号不能作为订单账号保存。已保存的订单账号不在列表中时，需从列表中重新选择订单账号后保存。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAccountList")]
        public AutoShareOwnerAccount[] OwnerAccountList{ get; set; }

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
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "OwnerAppID", this.OwnerAppID);
            this.SetParamSimple(map, prefix + "OwnerInvalidReason", this.OwnerInvalidReason);
            this.SetParamSimple(map, prefix + "OwnerManageAllMembers", this.OwnerManageAllMembers);
            this.SetParamSimple(map, prefix + "AccountScope", this.AccountScope);
            this.SetParamArrayObj(map, prefix + "ModuleList.", this.ModuleList);
            this.SetParamArrayObj(map, prefix + "OwnerAccountList.", this.OwnerAccountList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

