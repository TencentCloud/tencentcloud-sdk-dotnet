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

namespace TencentCloud.Fwm.V20250611.Models
{
    using System.Collections.Generic;

    public class StrategyResp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>策略Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyId")]
        public string StrategyId{ get; set; }

        /// <summary>
        /// <p>规则组Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// <p>产品类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// <p>规则组名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// <p>规则数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleCount")]
        public long? RuleCount{ get; set; }

        /// <summary>
        /// <p>策略状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleStatus")]
        public long? RuleStatus{ get; set; }

        /// <summary>
        /// <p>下发账号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiveAccount")]
        public ReceiveAccount[] ReceiveAccount{ get; set; }

        /// <summary>
        /// <p>优先级</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sequence")]
        public long? Sequence{ get; set; }

        /// <summary>
        /// <p>下发失败原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrMsg")]
        public string ErrMsg{ get; set; }

        /// <summary>
        /// <p>下发失败原因类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorType")]
        public string ErrorType{ get; set; }

        /// <summary>
        /// <p>更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>创建人</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateBy")]
        public string CreateBy{ get; set; }

        /// <summary>
        /// <p>更新人</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateBy")]
        public string UpdateBy{ get; set; }

        /// <summary>
        /// <p>执行区域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecArea")]
        public string ExecArea{ get; set; }

        /// <summary>
        /// <p>创建人名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateName")]
        public string CreateName{ get; set; }

        /// <summary>
        /// <p>更新人名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateName")]
        public string UpdateName{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StrategyId", this.StrategyId);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "RuleCount", this.RuleCount);
            this.SetParamSimple(map, prefix + "RuleStatus", this.RuleStatus);
            this.SetParamArrayObj(map, prefix + "ReceiveAccount.", this.ReceiveAccount);
            this.SetParamSimple(map, prefix + "Sequence", this.Sequence);
            this.SetParamSimple(map, prefix + "ErrMsg", this.ErrMsg);
            this.SetParamSimple(map, prefix + "ErrorType", this.ErrorType);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "CreateBy", this.CreateBy);
            this.SetParamSimple(map, prefix + "UpdateBy", this.UpdateBy);
            this.SetParamSimple(map, prefix + "ExecArea", this.ExecArea);
            this.SetParamSimple(map, prefix + "CreateName", this.CreateName);
            this.SetParamSimple(map, prefix + "UpdateName", this.UpdateName);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
        }
    }
}

