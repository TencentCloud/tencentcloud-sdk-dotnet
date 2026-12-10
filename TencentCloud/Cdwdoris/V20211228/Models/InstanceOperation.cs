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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class InstanceOperation : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 操作名称，例如“create_instance"、“scaleout_instance”等
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 操作结果，“Success"表示成功，”Fail"表示失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public string Result{ get; set; }

        /// <summary>
        /// 操作名称描述，例如“创建”，“修改集群名称”等
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desc")]
        public string Desc{ get; set; }

        /// <summary>
        /// 操作级别，例如“Critical", "Normal"等
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }

        /// <summary>
        /// 操作级别描述，例如“高危”，“一般”等
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LevelDesc")]
        public string LevelDesc{ get; set; }

        /// <summary>
        /// 操作开始时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// 操作结束时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// 操作结果描述，例如“成功”，“失败”
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultDesc")]
        public string ResultDesc{ get; set; }

        /// <summary>
        /// 操作用户ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperateUin")]
        public string OperateUin{ get; set; }

        /// <summary>
        /// 操作对应的jobid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public long? JobId{ get; set; }

        /// <summary>
        /// 操作明细
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationDetail")]
        public string OperationDetail{ get; set; }

        /// <summary>
        /// 计算组id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputerGroupId")]
        public string ComputerGroupId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Result", this.Result);
            this.SetParamSimple(map, prefix + "Desc", this.Desc);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "LevelDesc", this.LevelDesc);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "ResultDesc", this.ResultDesc);
            this.SetParamSimple(map, prefix + "OperateUin", this.OperateUin);
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamSimple(map, prefix + "OperationDetail", this.OperationDetail);
            this.SetParamSimple(map, prefix + "ComputerGroupId", this.ComputerGroupId);
        }
    }
}

