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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class ModifyUserGroupAttributesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模型路由实例ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelRouterId")]
        public string ModelRouterId{ get; set; }

        /// <summary>
        /// <p>待修改的用户组ID。不可为「未分组」虚拟分组 ugrp-ungrouped。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserGroupId")]
        public string UserGroupId{ get; set; }

        /// <summary>
        /// <p>用户组关联的预算ID。不传则不修改预算关联；传入有效 budget-xxx 则将该用户组关联到此预算（若已关联其它预算则替换为本预算）。仅支持关联/替换，不支持解绑——解绑请用 DisassociateBudget。预算与组内 Key、所属实例的预算各自独立判定。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BudgetId")]
        public string BudgetId{ get; set; }

        /// <summary>
        /// <p>用户组意图路由白名单（ir-xxx）。每一项须为该实例已创建的意图路由名。不传则不修改；传入即整体覆盖。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentRouters")]
        public string[] IntentRouters{ get; set; }

        /// <summary>
        /// <p>用户组真实模型白名单。每一项须为该实例已关联的模型名。不传则不修改；传入即整体覆盖。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Models")]
        public string[] Models{ get; set; }

        /// <summary>
        /// <p>用户组名称。不传则不修改；传入时长度不超过255个字符、同实例下唯一。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserGroupName")]
        public string UserGroupName{ get; set; }

        /// <summary>
        /// <p>Key轮转设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RotationConfig")]
        public RotationConfig RotationConfig{ get; set; }

        /// <summary>
        /// <p>用户组的业务优先级，用于QoS功能。</p><p>取值范围：[0, 2]</p><p>优先级数值越小，优先级越高。例如0即对应P0优先级。支持3档优先级配置。未配置时，将继承实例配置的默认业务优先级。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QoSPriority")]
        public ulong? QoSPriority{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelRouterId", this.ModelRouterId);
            this.SetParamSimple(map, prefix + "UserGroupId", this.UserGroupId);
            this.SetParamSimple(map, prefix + "BudgetId", this.BudgetId);
            this.SetParamArraySimple(map, prefix + "IntentRouters.", this.IntentRouters);
            this.SetParamArraySimple(map, prefix + "Models.", this.Models);
            this.SetParamSimple(map, prefix + "UserGroupName", this.UserGroupName);
            this.SetParamObj(map, prefix + "RotationConfig.", this.RotationConfig);
            this.SetParamSimple(map, prefix + "QoSPriority", this.QoSPriority);
        }
    }
}

