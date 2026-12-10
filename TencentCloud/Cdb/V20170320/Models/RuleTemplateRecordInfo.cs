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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class RuleTemplateRecordInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public long? TaskId{ get; set; }

        /// <summary>
        /// 修改前规则模板的详情。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyBeforeInfo")]
        public RuleTemplateInfo ModifyBeforeInfo{ get; set; }

        /// <summary>
        /// 修改后规则模板的详情。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyAfterInfo")]
        public RuleTemplateInfo ModifyAfterInfo{ get; set; }

        /// <summary>
        /// 影响的实例。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedInstances")]
        public string[] AffectedInstances{ get; set; }

        /// <summary>
        /// 操作人，账号uin。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public string Operator{ get; set; }

        /// <summary>
        /// 变更的时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamObj(map, prefix + "ModifyBeforeInfo.", this.ModifyBeforeInfo);
            this.SetParamObj(map, prefix + "ModifyAfterInfo.", this.ModifyAfterInfo);
            this.SetParamArraySimple(map, prefix + "AffectedInstances.", this.AffectedInstances);
            this.SetParamSimple(map, prefix + "Operator", this.Operator);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

