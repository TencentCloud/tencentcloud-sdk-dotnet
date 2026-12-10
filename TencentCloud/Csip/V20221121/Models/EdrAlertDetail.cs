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

    public class EdrAlertDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>主键ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// <p>租户ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// <p>告警唯一标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertId")]
        public string AlertId{ get; set; }

        /// <summary>
        /// <p>告警大类（英文枚举：VIRUS_TROJAN/ABNORMAL_LOGIN/HOST_BEHAVIOR/NETWORK_BEHAVIOR/LINK_ENGINE/K8S_API/APP_PROTECTION）</p><p>枚举值：</p><ul><li>VIRUS_TROJAN： 病毒木马</li><li>ABNORMAL_LOGIN： 异常登录</li><li>HOST_BEHAVIOR： 主机行为</li><li>NETWORK_BEHAVIOR： 网络行为</li><li>AI_LINK_ENGINE： 多行为攻击</li><li>K8S_API： K8s API 异常请求</li><li>APP_PROTECTION： 应用防护</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertCategory")]
        public string AlertCategory{ get; set; }

        /// <summary>
        /// <p>告警子类型（英文枚举：MALWARE_FILE/MALWARE_PROCESS/RISK_LOGIN/BRUTE_FORCE/DNS/BASH/PRIV_ESCALATION/REVERSE_SHELL/NET_ATTACK/VUL_DEFENCE/MEMORY_SHELL_INJECT/MEMORY_SHELL_SCAN/MULTI_BEHAVIOR_ATTACK/ABNORMAL_K8S_API_REQUEST）</p><p>枚举值：</p><ul><li>MALWARE_FILE： 恶意文件</li><li>MALWARE_PROCESS： 恶意进程</li><li>RISK_LOGIN： 异常登录</li><li>BRUTE_FORCE： 密码破解</li><li>MALICIOUS_REQUEST： 恶意请求</li><li>HIGH_RISK_COMMAND： 高危命令</li><li>PRIVILEGE_ESCALATION： 本地提权</li><li>REVERSE_SHELL： 反弹Shell</li><li>NETWORK_ATTACK： 网络攻击</li><li>VUL_DEFENSE： 漏洞防御</li><li>MEMORY_SHELL_INJECT： 内存马注入</li><li>MEMORY_SHELL_SCAN： 内存马扫描</li><li>MULTI_BEHAVIOR_ATTACK： 多行为攻击</li><li>ABNORMAL_K8S_API_REQUEST： K8s API 异常请求</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertSubType")]
        public string AlertSubType{ get; set; }

        /// <summary>
        /// <p>关联规则ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// <p>规则类型: 0-系统规则 1-用户自定义</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleType")]
        public long? RuleType{ get; set; }

        /// <summary>
        /// <p>告警等级（英文枚举：CRITICAL/HIGH/MEDIUM/LOW/INFO）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }

        /// <summary>
        /// <p>处理状态（英文枚举：PENDING/PROCESSED/WHITELISTED/ISOLATED/CLEANED/IGNORED/ISOLATING/RESTORING/BLOCKED/DELETED）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>ATT&amp;CK攻击阶段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackStage")]
        public string AttackStage{ get; set; }

        /// <summary>
        /// <p>检测模式（英文枚举：PRECISE/BALANCED/DEEP）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectMode")]
        public string DetectMode{ get; set; }

        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>主机UUID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuid")]
        public string Quuid{ get; set; }

        /// <summary>
        /// <p>聚合事件数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventCount")]
        public long? EventCount{ get; set; }

        /// <summary>
        /// <p>是否付费版</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsProVersion")]
        public long? IsProVersion{ get; set; }

        /// <summary>
        /// <p>告警来源（英文枚举：HOST/CONTAINER/K8S/CSIP）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertSource")]
        public string AlertSource{ get; set; }

        /// <summary>
        /// <p>容器镜像ID（保留字段，恒为空串）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageId")]
        public string ImageId{ get; set; }

        /// <summary>
        /// <p>容器ID（保留字段，恒为空串）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerId")]
        public string ContainerId{ get; set; }

        /// <summary>
        /// <p>集群ID。容器告警和 K8s API 异常请求告警有值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>首次发现时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstDetectTime")]
        public string FirstDetectTime{ get; set; }

        /// <summary>
        /// <p>最近发现时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestDetectTime")]
        public string LatestDetectTime{ get; set; }

        /// <summary>
        /// <p>规则名称（规则富化）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// <p>内容类型: md5/cmdline/dns/ip_inbound/ip_outbound/custom_file/process_network/k8s_api</p><p>枚举值：</p><ul><li>k8s_api： k8s api告警类型</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentType")]
        public string ContentType{ get; set; }

        /// <summary>
        /// <p>实例名（资产富化）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>公网IP（资产富化）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// <p>内网IP（资产富化）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIp")]
        public string PrivateIp{ get; set; }

        /// <summary>
        /// <p>告警详情JSON字符串（前端通过JSON.parse解析，空值为&quot;{}&quot;）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// <p>告警名称（子类型中英文名）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertName")]
        public string AlertName{ get; set; }

        /// <summary>
        /// <p>安全中心标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CSIPTags")]
        public CSIPTag[] CSIPTags{ get; set; }

        /// <summary>
        /// <p>危害描述（统一字段，合并原各子类型独立字段）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HarmDesc")]
        public string HarmDesc{ get; set; }

        /// <summary>
        /// <p>修复建议（统一字段）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuggestScheme")]
        public string SuggestScheme{ get; set; }

        /// <summary>
        /// <p>数据来源: vuldb/vdc/intel/default</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HarmDescSource")]
        public string HarmDescSource{ get; set; }

        /// <summary>
        /// <p>统一威胁情报标签（按子类型路由不同情报源）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThreatTags")]
        public string[] ThreatTags{ get; set; }

        /// <summary>
        /// <p>Base64解码后的命令（高危命令子类型独有）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BashCmdDecoded")]
        public string BashCmdDecoded{ get; set; }

        /// <summary>
        /// <p>漏洞名称（网络攻击子类型独有）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetVulName")]
        public string NetVulName{ get; set; }

        /// <summary>
        /// <p>CVE编号（网络攻击子类型独有）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetCVEId")]
        public string NetCVEId{ get; set; }

        /// <summary>
        /// <p>异常行为（网络攻击子类型独有）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetAbnormalAction")]
        public string NetAbnormalAction{ get; set; }

        /// <summary>
        /// <p>IP情报信息（为空时不返回）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPIntel")]
        public IPIntelInfo IPIntel{ get; set; }

        /// <summary>
        /// <p>多行为攻击规则类型分类: sequence/threshold/command</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultiBehaviorDetectionMode")]
        public string MultiBehaviorDetectionMode{ get; set; }

        /// <summary>
        /// <p>告警来源描述（按子类型派生，描述哪个引擎/规则检出）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceDesc")]
        public string SourceDesc{ get; set; }

        /// <summary>
        /// <p>处理时间参数格式：2026-05-26 19:45:48</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>情报富化结果来源（标识本次详情是否成功命中外部情报）；取值 &quot;VDC&quot; / &quot;IPAnalysis&quot; / &quot;BreakingTI&quot; / 空串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntelSource")]
        public string IntelSource{ get; set; }

        /// <summary>
        /// <p>综合研判，中英文已翻译，中：恶意/安全/未知；英：Malicious/Safe/Unknown</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Verdict")]
        public string Verdict{ get; set; }

        /// <summary>
        /// <p>研判依据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerdictBasis")]
        public string VerdictBasis{ get; set; }

        /// <summary>
        /// <p>病毒名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirusName")]
        public string VirusName{ get; set; }

        /// <summary>
        /// <p>病毒家族</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirusFamily")]
        public string VirusFamily{ get; set; }

        /// <summary>
        /// <p>NetResponsePayload 响应数据包（base64 编码后的字符串）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetResponsePayload")]
        public string NetResponsePayload{ get; set; }

        /// <summary>
        /// <p>服务进程信息（base64 编码后的 JSON 字符串）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetSvcPs")]
        public string NetSvcPs{ get; set; }

        /// <summary>
        /// <p>容器名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerName")]
        public string ContainerName{ get; set; }

        /// <summary>
        /// <p>容器镜像名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageName")]
        public string ImageName{ get; set; }

        /// <summary>
        /// <p>集群名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// <p>容器运行状态（原始枚举 RUNNING/PAUSED/STOPPED…，前端自行映射）</p><p>枚举值：</p><ul><li>RUNNING： 运行</li><li>PAUSED： 暂停</li><li>STOPPED： 停止</li><li>CREATED： 已经创建</li><li>DESTROYED： 已销毁</li><li>RESTARTING： 重启中</li><li>REMOVING： 迁移中</li><li>DEAD： DEAD</li><li>UNKNOWN： 未知</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunStatus")]
        public string RunStatus{ get; set; }

        /// <summary>
        /// <p>POD 名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodName")]
        public string PodName{ get; set; }

        /// <summary>
        /// <p>POD IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodIp")]
        public string PodIp{ get; set; }

        /// <summary>
        /// <p>命名空间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// <p>POD 负载类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodWorkloadType")]
        public string PodWorkloadType{ get; set; }

        /// <summary>
        /// <p>集群 ca 证书 md5</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterCaMD5")]
        public string ClusterCaMD5{ get; set; }

        /// <summary>
        /// <p>POD 唯一 id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodUniqueId")]
        public string PodUniqueId{ get; set; }

        /// <summary>
        /// <p>应用防护漏洞名称/攻击类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RaspAttackType")]
        public string RaspAttackType{ get; set; }

        /// <summary>
        /// <p>Java 内存马类型展示名，仅 MEMORY_SHELL_SCAN返回</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemshellTypeName")]
        public string MemshellTypeName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "AlertId", this.AlertId);
            this.SetParamSimple(map, prefix + "AlertCategory", this.AlertCategory);
            this.SetParamSimple(map, prefix + "AlertSubType", this.AlertSubType);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "RuleType", this.RuleType);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "AttackStage", this.AttackStage);
            this.SetParamSimple(map, prefix + "DetectMode", this.DetectMode);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Quuid", this.Quuid);
            this.SetParamSimple(map, prefix + "EventCount", this.EventCount);
            this.SetParamSimple(map, prefix + "IsProVersion", this.IsProVersion);
            this.SetParamSimple(map, prefix + "AlertSource", this.AlertSource);
            this.SetParamSimple(map, prefix + "ImageId", this.ImageId);
            this.SetParamSimple(map, prefix + "ContainerId", this.ContainerId);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "FirstDetectTime", this.FirstDetectTime);
            this.SetParamSimple(map, prefix + "LatestDetectTime", this.LatestDetectTime);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "ContentType", this.ContentType);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "PrivateIp", this.PrivateIp);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "AlertName", this.AlertName);
            this.SetParamArrayObj(map, prefix + "CSIPTags.", this.CSIPTags);
            this.SetParamSimple(map, prefix + "HarmDesc", this.HarmDesc);
            this.SetParamSimple(map, prefix + "SuggestScheme", this.SuggestScheme);
            this.SetParamSimple(map, prefix + "HarmDescSource", this.HarmDescSource);
            this.SetParamArraySimple(map, prefix + "ThreatTags.", this.ThreatTags);
            this.SetParamSimple(map, prefix + "BashCmdDecoded", this.BashCmdDecoded);
            this.SetParamSimple(map, prefix + "NetVulName", this.NetVulName);
            this.SetParamSimple(map, prefix + "NetCVEId", this.NetCVEId);
            this.SetParamSimple(map, prefix + "NetAbnormalAction", this.NetAbnormalAction);
            this.SetParamObj(map, prefix + "IPIntel.", this.IPIntel);
            this.SetParamSimple(map, prefix + "MultiBehaviorDetectionMode", this.MultiBehaviorDetectionMode);
            this.SetParamSimple(map, prefix + "SourceDesc", this.SourceDesc);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "IntelSource", this.IntelSource);
            this.SetParamSimple(map, prefix + "Verdict", this.Verdict);
            this.SetParamSimple(map, prefix + "VerdictBasis", this.VerdictBasis);
            this.SetParamSimple(map, prefix + "VirusName", this.VirusName);
            this.SetParamSimple(map, prefix + "VirusFamily", this.VirusFamily);
            this.SetParamSimple(map, prefix + "NetResponsePayload", this.NetResponsePayload);
            this.SetParamSimple(map, prefix + "NetSvcPs", this.NetSvcPs);
            this.SetParamSimple(map, prefix + "ContainerName", this.ContainerName);
            this.SetParamSimple(map, prefix + "ImageName", this.ImageName);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "RunStatus", this.RunStatus);
            this.SetParamSimple(map, prefix + "PodName", this.PodName);
            this.SetParamSimple(map, prefix + "PodIp", this.PodIp);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "PodWorkloadType", this.PodWorkloadType);
            this.SetParamSimple(map, prefix + "ClusterCaMD5", this.ClusterCaMD5);
            this.SetParamSimple(map, prefix + "PodUniqueId", this.PodUniqueId);
            this.SetParamSimple(map, prefix + "RaspAttackType", this.RaspAttackType);
            this.SetParamSimple(map, prefix + "MemshellTypeName", this.MemshellTypeName);
        }
    }
}

