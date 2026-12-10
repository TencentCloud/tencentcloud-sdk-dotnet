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

    public class LogAnalysisDeliveryCategory : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>产品名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// <p>日志分类</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogCategory")]
        public string LogCategory{ get; set; }

        /// <summary>
        /// <p>分类级投递开关 0关闭 1开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public long? Switch{ get; set; }

        /// <summary>
        /// <p>分类级聚合投递状态，只读字段，写入时忽略。0未配置 1正常 2异常 4已关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliveryStatus")]
        public long? DeliveryStatus{ get; set; }

        /// <summary>
        /// <p>该分类下的全部投递规则组。请求即完整集合：库里存在而本次未提交的规则组会被删除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleGroups")]
        public LogAnalysisDeliveryRuleGroup[] RuleGroups{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamSimple(map, prefix + "LogCategory", this.LogCategory);
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamSimple(map, prefix + "DeliveryStatus", this.DeliveryStatus);
            this.SetParamArrayObj(map, prefix + "RuleGroups.", this.RuleGroups);
        }
    }
}

