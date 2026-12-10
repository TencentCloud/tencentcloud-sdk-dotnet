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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class ImageDenyEvent : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 事件类型 EVENT_RISK:风险事件类型，EVENT_PRIVILEGE:特权
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventType")]
        public string EventType{ get; set; }

        /// <summary>
        /// 规则名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// 规则RuleID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleID")]
        public string RuleID{ get; set; }

        /// <summary>
        /// 规则类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleType")]
        public string RuleType{ get; set; }

        /// <summary>
        /// 规则启用状态 0:开启，1:关闭
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleStatus")]
        public long? RuleStatus{ get; set; }

        /// <summary>
        /// 规则策略状态 IN_THE_TEST ：观察中，IN_EFFECT：生效中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleEffectStatus")]
        public string RuleEffectStatus{ get; set; }

        /// <summary>
        /// 规则内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleInfo")]
        public string[] RuleInfo{ get; set; }

        /// <summary>
        /// 规则描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleDescription")]
        public string RuleDescription{ get; set; }

        /// <summary>
        /// 镜像ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageID")]
        public string ImageID{ get; set; }

        /// <summary>
        /// 镜像名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageName")]
        public string ImageName{ get; set; }

        /// <summary>
        /// 节点名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeName")]
        public string NodeName{ get; set; }

        /// <summary>
        /// 内网IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeIP")]
        public string NodeIP{ get; set; }

        /// <summary>
        /// 主机Quuid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QUUID")]
        public string QUUID{ get; set; }

        /// <summary>
        /// 首次生成时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FoundTime")]
        public string FoundTime{ get; set; }

        /// <summary>
        /// 最近生成时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestFoundTime")]
        public string LatestFoundTime{ get; set; }

        /// <summary>
        /// 事件数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventCount")]
        public long? EventCount{ get; set; }

        /// <summary>
        /// 执行动作:
        /// BEHAVIOR_ALERT:告警，
        /// BEHAVIOR_HOLDUP_SUCCESSED:拦截
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DealBehavior")]
        public string DealBehavior{ get; set; }

        /// <summary>
        /// 事件ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventID")]
        public long? EventID{ get; set; }

        /// <summary>
        /// 外网IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIP")]
        public string PublicIP{ get; set; }

        /// <summary>
        /// 节点ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeID")]
        public string NodeID{ get; set; }

        /// <summary>
        /// 集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterID")]
        public string ClusterID{ get; set; }

        /// <summary>
        /// 节点类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeType")]
        public string NodeType{ get; set; }

        /// <summary>
        /// 超级节点唯一id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeUniqueID")]
        public string NodeUniqueID{ get; set; }

        /// <summary>
        /// pod ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodIP")]
        public string PodIP{ get; set; }

        /// <summary>
        /// pod name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodName")]
        public string PodName{ get; set; }

        /// <summary>
        /// 集群名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// 镜像仓库信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageRegistryInfo")]
        public ImageRegistryInfo ImageRegistryInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EventType", this.EventType);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "RuleID", this.RuleID);
            this.SetParamSimple(map, prefix + "RuleType", this.RuleType);
            this.SetParamSimple(map, prefix + "RuleStatus", this.RuleStatus);
            this.SetParamSimple(map, prefix + "RuleEffectStatus", this.RuleEffectStatus);
            this.SetParamArraySimple(map, prefix + "RuleInfo.", this.RuleInfo);
            this.SetParamSimple(map, prefix + "RuleDescription", this.RuleDescription);
            this.SetParamSimple(map, prefix + "ImageID", this.ImageID);
            this.SetParamSimple(map, prefix + "ImageName", this.ImageName);
            this.SetParamSimple(map, prefix + "NodeName", this.NodeName);
            this.SetParamSimple(map, prefix + "NodeIP", this.NodeIP);
            this.SetParamSimple(map, prefix + "QUUID", this.QUUID);
            this.SetParamSimple(map, prefix + "FoundTime", this.FoundTime);
            this.SetParamSimple(map, prefix + "LatestFoundTime", this.LatestFoundTime);
            this.SetParamSimple(map, prefix + "EventCount", this.EventCount);
            this.SetParamSimple(map, prefix + "DealBehavior", this.DealBehavior);
            this.SetParamSimple(map, prefix + "EventID", this.EventID);
            this.SetParamSimple(map, prefix + "PublicIP", this.PublicIP);
            this.SetParamSimple(map, prefix + "NodeID", this.NodeID);
            this.SetParamSimple(map, prefix + "ClusterID", this.ClusterID);
            this.SetParamSimple(map, prefix + "NodeType", this.NodeType);
            this.SetParamSimple(map, prefix + "NodeUniqueID", this.NodeUniqueID);
            this.SetParamSimple(map, prefix + "PodIP", this.PodIP);
            this.SetParamSimple(map, prefix + "PodName", this.PodName);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamObj(map, prefix + "ImageRegistryInfo.", this.ImageRegistryInfo);
        }
    }
}

