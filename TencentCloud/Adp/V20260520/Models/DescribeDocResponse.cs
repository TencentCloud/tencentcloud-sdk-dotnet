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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class DescribeDocResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>文档链接（外部链接 + COS 链接）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocLink")]
        public DocLink DocLink{ get; set; }

        /// <summary>
        /// <p>解析配置（分割规则、内容过滤等）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParseConfig")]
        public DocParseConfig ParseConfig{ get; set; }

        /// <summary>
        /// <p>文档基础信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Summary")]
        public DocSummary Summary{ get; set; }

        /// <summary>
        /// <p>开关配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public DocSwitch Switch{ get; set; }

        /// <summary>
        /// <p>更新周期配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatePeriod")]
        public DocUpdatePeriod UpdatePeriod{ get; set; }

        /// <summary>
        /// <p>用户访问配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAccessConfig")]
        public UserAccessConfig UserAccessConfig{ get; set; }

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
            this.SetParamObj(map, prefix + "DocLink.", this.DocLink);
            this.SetParamObj(map, prefix + "ParseConfig.", this.ParseConfig);
            this.SetParamObj(map, prefix + "Summary.", this.Summary);
            this.SetParamObj(map, prefix + "Switch.", this.Switch);
            this.SetParamObj(map, prefix + "UpdatePeriod.", this.UpdatePeriod);
            this.SetParamObj(map, prefix + "UserAccessConfig.", this.UserAccessConfig);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

