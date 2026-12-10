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

namespace TencentCloud.Oceanus.V20190422.Models
{
    using System.Collections.Generic;

    public class CreateJobRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>作业名称，允许输入长度小于50个字符的中文、英文、数字、-（横线）、_（下划线）、.（点），且符号必须半角字符。注意作业名不能和现有作业同名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>作业的类型，1 表示 SQL 作业，2 表示 JAR 作业</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobType")]
        public long? JobType{ get; set; }

        /// <summary>
        /// <p>集群的类型，1 表示共享集群，2 表示独享集群</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public long? ClusterType{ get; set; }

        /// <summary>
        /// <p>当 ClusterType=2 时，必选，用来指定该作业提交的独享集群 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>设置每 CU 的内存规格，单位为 GB，支持 2、4、8、16（需申请开通白名单后使用）。默认为 4，即 1 CU 对应 4 GB 的运行内存</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CuMem")]
        public ulong? CuMem{ get; set; }

        /// <summary>
        /// <p>作业的备注信息，可以随意设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>作业名所属文件夹ID，根目录为&quot;root&quot;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FolderId")]
        public string FolderId{ get; set; }

        /// <summary>
        /// <p>作业运行的Flink版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlinkVersion")]
        public string FlinkVersion{ get; set; }

        /// <summary>
        /// <p>工作空间 SerialId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkSpaceId")]
        public string WorkSpaceId{ get; set; }

        /// <summary>
        /// <p>作业标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>作业描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>开启默认告警</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenJobDefaultAlarm")]
        public long? OpenJobDefaultAlarm{ get; set; }

        /// <summary>
        /// <p>用户Uid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uid")]
        public long? Uid{ get; set; }

        /// <summary>
        /// <p>jdk版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JdkVersion")]
        public string JdkVersion{ get; set; }

        /// <summary>
        /// <p>运行模式</p><p>枚举值：</p><ul><li>0： 流</li><li>1： 批</li><li>2： 增量</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningMode")]
        public long? RunningMode{ get; set; }

        /// <summary>
        /// <p>增量作业开启调度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleEnabled")]
        public long? ScheduleEnabled{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "JobType", this.JobType);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "CuMem", this.CuMem);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "FolderId", this.FolderId);
            this.SetParamSimple(map, prefix + "FlinkVersion", this.FlinkVersion);
            this.SetParamSimple(map, prefix + "WorkSpaceId", this.WorkSpaceId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "OpenJobDefaultAlarm", this.OpenJobDefaultAlarm);
            this.SetParamSimple(map, prefix + "Uid", this.Uid);
            this.SetParamSimple(map, prefix + "JdkVersion", this.JdkVersion);
            this.SetParamSimple(map, prefix + "RunningMode", this.RunningMode);
            this.SetParamSimple(map, prefix + "ScheduleEnabled", this.ScheduleEnabled);
        }
    }
}

