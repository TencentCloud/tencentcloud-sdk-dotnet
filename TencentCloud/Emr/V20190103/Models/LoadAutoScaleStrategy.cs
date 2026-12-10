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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class LoadAutoScaleStrategy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 规则ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyId")]
        public long? StrategyId{ get; set; }

        /// <summary>
        /// 规则名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyName")]
        public string StrategyName{ get; set; }

        /// <summary>
        /// 规则生效冷却时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CalmDownTime")]
        public long? CalmDownTime{ get; set; }

        /// <summary>
        /// 扩缩容动作，1表示扩容，2表示缩容。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScaleAction")]
        public long? ScaleAction{ get; set; }

        /// <summary>
        /// 每次规则生效时的扩缩容数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScaleNum")]
        public long? ScaleNum{ get; set; }

        /// <summary>
        /// 指标处理方法，1表示MAX，2表示MIN，3表示AVG。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessMethod")]
        public long? ProcessMethod{ get; set; }

        /// <summary>
        /// 规则优先级，添加时无效，默认为自增。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public long? Priority{ get; set; }

        /// <summary>
        /// 规则状态，1表示启动，3表示禁用。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyStatus")]
        public long? StrategyStatus{ get; set; }

        /// <summary>
        /// 规则扩容指定 yarn node label
        /// </summary>
        [Newtonsoft.Json.JsonProperty("YarnNodeLabel")]
        public string YarnNodeLabel{ get; set; }

        /// <summary>
        /// 规则生效的有效时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodValid")]
        public string PeriodValid{ get; set; }

        /// <summary>
        /// 优雅缩容开关
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GraceDownFlag")]
        public bool? GraceDownFlag{ get; set; }

        /// <summary>
        /// 优雅缩容等待时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GraceDownTime")]
        public long? GraceDownTime{ get; set; }

        /// <summary>
        /// 是否开启任务保护
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GraceDownProtectFlag")]
        public bool? GraceDownProtectFlag{ get; set; }

        /// <summary>
        /// 绑定标签列表
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// 预设配置组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigGroupAssigned")]
        public string ConfigGroupAssigned{ get; set; }

        /// <summary>
        /// 扩容资源计算方法，"DEFAULT","INSTANCE", "CPU", "MEMORYGB"。
        /// "DEFAULT"表示默认方式，与"INSTANCE"意义相同。
        /// "INSTANCE"表示按照节点计算，默认方式。
        /// "CPU"表示按照机器的核数计算。
        /// "MEMORYGB"表示按照机器内存数计算。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MeasureMethod")]
        public string MeasureMethod{ get; set; }

        /// <summary>
        /// 节点部署服务列表，例如["HDFS-3.1.2","YARN-3.1.2"]。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SoftDeployDesc")]
        public string[] SoftDeployDesc{ get; set; }

        /// <summary>
        /// 启动进程列表，例如["NodeManager"]。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceNodeDesc")]
        public string ServiceNodeDesc{ get; set; }

        /// <summary>
        /// 启动进程列表。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceNodeInfo")]
        public long?[] ServiceNodeInfo{ get; set; }

        /// <summary>
        /// 节点部署服务列表。部署服务仅填写HDFS、YARN。[组件名对应的映射关系表](https://cloud.tencent.com/document/product/589/98760)
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SoftDeployInfo")]
        public long?[] SoftDeployInfo{ get; set; }

        /// <summary>
        /// 多指标触发条件
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadMetricsConditions")]
        public LoadMetricsConditions LoadMetricsConditions{ get; set; }

        /// <summary>
        /// 伸缩组Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public long? GroupId{ get; set; }

        /// <summary>
        /// soft例如yarn
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Soft")]
        public string Soft{ get; set; }

        /// <summary>
        /// 任务保护时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GraceDownProtectTime")]
        public long? GraceDownProtectTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StrategyId", this.StrategyId);
            this.SetParamSimple(map, prefix + "StrategyName", this.StrategyName);
            this.SetParamSimple(map, prefix + "CalmDownTime", this.CalmDownTime);
            this.SetParamSimple(map, prefix + "ScaleAction", this.ScaleAction);
            this.SetParamSimple(map, prefix + "ScaleNum", this.ScaleNum);
            this.SetParamSimple(map, prefix + "ProcessMethod", this.ProcessMethod);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
            this.SetParamSimple(map, prefix + "StrategyStatus", this.StrategyStatus);
            this.SetParamSimple(map, prefix + "YarnNodeLabel", this.YarnNodeLabel);
            this.SetParamSimple(map, prefix + "PeriodValid", this.PeriodValid);
            this.SetParamSimple(map, prefix + "GraceDownFlag", this.GraceDownFlag);
            this.SetParamSimple(map, prefix + "GraceDownTime", this.GraceDownTime);
            this.SetParamSimple(map, prefix + "GraceDownProtectFlag", this.GraceDownProtectFlag);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "ConfigGroupAssigned", this.ConfigGroupAssigned);
            this.SetParamSimple(map, prefix + "MeasureMethod", this.MeasureMethod);
            this.SetParamArraySimple(map, prefix + "SoftDeployDesc.", this.SoftDeployDesc);
            this.SetParamSimple(map, prefix + "ServiceNodeDesc", this.ServiceNodeDesc);
            this.SetParamArraySimple(map, prefix + "ServiceNodeInfo.", this.ServiceNodeInfo);
            this.SetParamArraySimple(map, prefix + "SoftDeployInfo.", this.SoftDeployInfo);
            this.SetParamObj(map, prefix + "LoadMetricsConditions.", this.LoadMetricsConditions);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "Soft", this.Soft);
            this.SetParamSimple(map, prefix + "GraceDownProtectTime", this.GraceDownProtectTime);
        }
    }
}

