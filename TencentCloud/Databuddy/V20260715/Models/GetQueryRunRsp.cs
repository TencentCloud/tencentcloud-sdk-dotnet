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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class GetQueryRunRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>执行内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// <p>执行耗时(毫秒)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CostTime")]
        public string CostTime{ get; set; }

        /// <summary>
        /// <p>执行开始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Dashboard 配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DashBoardConf")]
        public string DashBoardConf{ get; set; }

        /// <summary>
        /// <p>结果数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public string Data{ get; set; }

        /// <summary>
        /// <p>结果文件路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultFilePath")]
        public string ResultFilePath{ get; set; }

        /// <summary>
        /// <p>结果字段列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultSchema")]
        public QueryResultColumn[] ResultSchema{ get; set; }

        /// <summary>
        /// <p>结果总行数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public string TotalCount{ get; set; }

        /// <summary>
        /// <p>Dashboard 配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DashboardConf")]
        public string DashboardConf{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "CostTime", this.CostTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "DashBoardConf", this.DashBoardConf);
            this.SetParamSimple(map, prefix + "Data", this.Data);
            this.SetParamSimple(map, prefix + "ResultFilePath", this.ResultFilePath);
            this.SetParamArrayObj(map, prefix + "ResultSchema.", this.ResultSchema);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "DashboardConf", this.DashboardConf);
        }
    }
}

