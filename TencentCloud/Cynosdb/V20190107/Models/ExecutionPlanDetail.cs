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

    public class ExecutionPlanDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模板ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateID")]
        public string TemplateID{ get; set; }

        /// <summary>
        /// <p>数据库名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Db")]
        public string Db{ get; set; }

        /// <summary>
        /// <p>原始SQL样例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQLSample")]
        public string SQLSample{ get; set; }

        /// <summary>
        /// <p>改写后SQL样例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQLSampleRewritten")]
        public string SQLSampleRewritten{ get; set; }

        /// <summary>
        /// <p>优化前执行计划- 列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TablePlanBefore")]
        public ExplainRow[] TablePlanBefore{ get; set; }

        /// <summary>
        /// <p>优化后执行计划 - 列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TablePlanAfter")]
        public ExplainRow[] TablePlanAfter{ get; set; }

        /// <summary>
        /// <p>优化前树形执行计划</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TreePlanBefore")]
        public string TreePlanBefore{ get; set; }

        /// <summary>
        /// <p>优化后树形执行计划</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TreePlanAfter")]
        public string TreePlanAfter{ get; set; }

        /// <summary>
        /// <p>优化前查询时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryTimeBefore")]
        public float? QueryTimeBefore{ get; set; }

        /// <summary>
        /// <p>优化后查询时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryTimeAfter")]
        public float? QueryTimeAfter{ get; set; }

        /// <summary>
        /// <p>优化前扫描行数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQLScanRowsBefore")]
        public long? SQLScanRowsBefore{ get; set; }

        /// <summary>
        /// <p>优化后扫描行数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQLScanRowsAfter")]
        public long? SQLScanRowsAfter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateID", this.TemplateID);
            this.SetParamSimple(map, prefix + "Db", this.Db);
            this.SetParamSimple(map, prefix + "SQLSample", this.SQLSample);
            this.SetParamSimple(map, prefix + "SQLSampleRewritten", this.SQLSampleRewritten);
            this.SetParamArrayObj(map, prefix + "TablePlanBefore.", this.TablePlanBefore);
            this.SetParamArrayObj(map, prefix + "TablePlanAfter.", this.TablePlanAfter);
            this.SetParamSimple(map, prefix + "TreePlanBefore", this.TreePlanBefore);
            this.SetParamSimple(map, prefix + "TreePlanAfter", this.TreePlanAfter);
            this.SetParamSimple(map, prefix + "QueryTimeBefore", this.QueryTimeBefore);
            this.SetParamSimple(map, prefix + "QueryTimeAfter", this.QueryTimeAfter);
            this.SetParamSimple(map, prefix + "SQLScanRowsBefore", this.SQLScanRowsBefore);
            this.SetParamSimple(map, prefix + "SQLScanRowsAfter", this.SQLScanRowsAfter);
        }
    }
}

